using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Semantics;

/// <summary>
/// Проход по выражениям: вычисляет атрибут ResultType каждого выражения и проверяет правила В1–В4
/// (типы операндов операций, тип условия, соответствие типа значения типу приёмника,
/// типы аргументов встроенных функций).
/// Использует привязки имён и сигнатуры, записанные предыдущими проходами.
/// Выражение с неизвестным типом (имя не найдено, вызов не разобран) не порождает новых нарушений:
/// первопричина уже записана проходом, который её нашёл.
/// </summary>
public sealed class ExpressionTypePass : AbstractPass
{
    private DataType _returnType;

    public ExpressionTypePass(SemanticErrors errors)
        : base(errors)
    {
    }

    public override void Visit(FunctionDeclaration node)
    {
        _returnType = node.ReturnType;
        base.Visit(node);
    }

    public override void Visit(VariableDeclarationStatement node)
    {
        VisitOperand(node.Initializer, node.DeclaredType, node.Initializer.Position);
    }

    public override void Visit(AssignmentStatement node)
    {
        if (node.Target is null)
        {
            node.Value.Accept(this);
            return;
        }

        VisitOperand(node.Value, node.Target.DeclaredType, node.Value.Position);
    }

    public override void Visit(ReturnStatement node)
    {
        base.Visit(node);
        if (node.Value is not null && _returnType != DataType.Void)
        {
            CheckType(node.Value, _returnType, node.Value.Position);
        }
    }

    public override void Visit(IfStatement node)
    {
        VisitOperand(node.Condition, DataType.Bool, node.Condition.Position);
        node.ThenBranch.Accept(this);
        node.ElseBranch?.Accept(this);
    }

    public override void Visit(WhileStatement node)
    {
        VisitOperand(node.Condition, DataType.Bool, node.Condition.Position);
        node.Body.Accept(this);
    }

    public override void Visit(ForStatement node)
    {
        node.Initializer?.Accept(this);
        if (node.Condition is not null)
        {
            VisitOperand(node.Condition, DataType.Bool, node.Condition.Position);
        }

        node.Step?.Accept(this);
        node.Body.Accept(this);
    }

    public override void Visit(VariableExpression node)
    {
        node.ResultType = node.Target?.DeclaredType ?? DataType.Unknown;
    }

    public override void Visit(IntLiteralExpression node)
    {
        node.ResultType = DataType.Int;
    }

    public override void Visit(FloatLiteralExpression node)
    {
        node.ResultType = DataType.Float;
    }

    public override void Visit(BoolLiteralExpression node)
    {
        node.ResultType = DataType.Bool;
    }

    public override void Visit(StringLiteralExpression node)
    {
        node.ResultType = DataType.String;
    }

    public override void Visit(ArrayCreationExpression node)
    {
        node.ResultType = node.ArrayType.ResolvedType;
        if (node.Length is not null)
        {
            VisitOperand(node.Length, DataType.Int, node.Length.Position);
        }

        DataType elementType = node.ResultType.ElementType();
        foreach (Expression element in node.Elements)
        {
            VisitOperand(element, elementType, element.Position);
        }
    }

    public override void Visit(IndexExpression node)
    {
        node.Array.Accept(this);
        node.ResultType = node.Array.ResultType.ElementType();
        if (node.ResultType == DataType.Unknown && node.Array.ResultType != DataType.Unknown)
        {
            ReportTypeError(node.Array, "массив", node.Position);
        }

        VisitOperand(node.Index, DataType.Int, node.Index.Position);
    }

    public override void Visit(IndexAssignmentStatement node)
    {
        node.Target.Accept(this);
        VisitOperand(node.Value, node.Target.ResultType, node.Value.Position);
    }

    public override void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
        if (node.Operator == UnaryOperator.Not)
        {
            CheckType(node.Operand, DataType.Bool, node.Position);
            node.ResultType = DataType.Bool;
            return;
        }

        RequireNumeric(node.Operand, node.Position);
        node.ResultType = IsNumeric(node.Operand.ResultType) ? node.Operand.ResultType : DataType.Unknown;
    }

    public override void Visit(BinaryExpression node)
    {
        node.Left.Accept(this);
        DataType operandType = node.Left.ResultType;
        switch (node.Operator)
        {
            case BinaryOperator.And:
            case BinaryOperator.Or:
                operandType = DataType.Bool;
                CheckType(node.Left, operandType, node.Position);
                break;
            case BinaryOperator.Remainder:
                operandType = DataType.Int;
                CheckType(node.Left, operandType, node.Position);
                break;
            case BinaryOperator.Add when operandType == DataType.String:
            case BinaryOperator.Equal or BinaryOperator.NotEqual when operandType is DataType.Bool or DataType.String:
                break;
            case BinaryOperator.Equal or BinaryOperator.NotEqual when operandType.ElementType() != DataType.Unknown:
                Errors.Report("массивы нельзя сравнивать", node.Position);
                operandType = DataType.Unknown;
                break;
            default:
                RequireNumeric(node.Left, node.Position);
                operandType = IsNumeric(operandType) ? operandType : DataType.Unknown;
                break;
        }

        // Даже если вычислитель пропустит правый операнд, он должен пройти проверку типов.
        VisitOperand(node.Right, operandType, node.Position);
        node.ResultType = node.Operator.IsComparison() ? DataType.Bool : operandType;
    }

    public override void Visit(CallExpression node)
    {
        node.ResultType = node.Target?.ReturnType ?? DataType.Unknown;
        for (int i = 0; i < node.Arguments.Count; ++i)
        {
            Expression argument = node.Arguments[i];
            if (node.Target is null)
            {
                argument.Accept(this);
            }
            else
            {
                VisitOperand(argument, node.Target.GetParameterType(i), argument.Position);
            }
        }

        if (node.Target is BuiltinFunctionDescriptor && node.Arguments.Count == 1)
        {
            CheckBuiltinOperand(node, node.Arguments[0]);
        }
    }

    private void CheckBuiltinOperand(CallExpression node, Expression argument)
    {
        DataType type = argument.ResultType;
        if (type == DataType.Unknown)
        {
            return;
        }

        switch (node.Callee)
        {
            case BuiltinFunctions.Length when type != DataType.String && type.ElementType() == DataType.Unknown:
                ReportTypeError(argument, "строка или массив", argument.Position);
                break;
            case BuiltinFunctions.Copy:
                if (type.ElementType() == DataType.Unknown)
                {
                    ReportTypeError(argument, "массив", argument.Position);
                }
                else
                {
                    node.ResultType = type;
                }

                break;
            case BuiltinFunctions.ToStringFunction:
                RequireNumeric(argument, argument.Position);
                break;
        }
    }

    private static bool IsNumeric(DataType type)
    {
        return type is DataType.Int or DataType.Float;
    }

    private void RequireNumeric(Expression expression, SourcePosition position)
    {
        if (expression.ResultType != DataType.Unknown && !IsNumeric(expression.ResultType))
        {
            ReportTypeError(expression, "числовое значение", position);
        }
    }

    // Для оператора ошибка указывает на его знак, для аргумента вызова — на сам аргумент.
    private void VisitOperand(Expression expression, DataType expected, SourcePosition requiredAt)
    {
        expression.Accept(this);
        CheckType(expression, expected, requiredAt);
    }

    private void CheckType(Expression expression, DataType expected, SourcePosition requiredAt)
    {
        if (expression.ResultType == expected || expression.ResultType == DataType.Unknown || expected == DataType.Unknown)
        {
            return;
        }

        ReportTypeError(expression, $"значение типа {DescribeType(expected)}", requiredAt);
    }

    // Для вызова процедуры указываем, какая функция не возвращает значение.
    private void ReportTypeError(Expression expression, string expected, SourcePosition position)
    {
        if (expression is CallExpression { ResultType: DataType.Void } call)
        {
            Errors.Report($"{call.Callee} не возвращает значение", position);
            return;
        }

        Errors.Report($"ожидается {expected}, получено значение типа {DescribeType(expression.ResultType)}", position);
    }

    private static string DescribeType(DataType type)
    {
        return type switch
        {
            DataType.Int => "int",
            DataType.Float => "float",
            DataType.Bool => "bool",
            DataType.String => "string",
            _ when type.ElementType() != DataType.Unknown => DescribeType(type.ElementType()) + "[]",
            _ => throw new InvalidOperationException("У значения нет типа, который можно назвать в сообщении об ошибке"),
        };
    }
}