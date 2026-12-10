using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Semantics;

/// <summary>Проверяет типы операндов, аргументов и возвращаемых значений.
/// Использует привязки имён и сигнатуры, записанные предыдущими проходами.</summary>
public sealed class ExpressionTypePass : AbstractPass
{
    private DataType _returnType;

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
        VisitOperand(node.Value, node.Target!.DeclaredType, node.Value.Position);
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
        node.ResultType = node.Target!.DeclaredType;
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

    public override void Visit(UnaryExpression node)
    {
        node.Operand.Accept(this);
        if (node.Operator == UnaryOperator.Not)
        {
            CheckType(node.Operand, DataType.Bool, node.Position);
        }
        else
        {
            RequireNumeric(node.Operand, node.Position);
        }

        node.ResultType = node.Operand.ResultType;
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
            case BinaryOperator.Equal or BinaryOperator.NotEqual when operandType == DataType.Bool:
                break;
            default:
                RequireNumeric(node.Left, node.Position);
                break;
        }

        // Даже если вычислитель пропустит правый операнд, он должен пройти проверку типов.
        VisitOperand(node.Right, operandType, node.Position);
        node.ResultType = node.Operator.IsComparison() ? DataType.Bool : operandType;
    }

    public override void Visit(CallExpression node)
    {
        for (int i = 0; i < node.Arguments.Count; ++i)
        {
            Expression argument = node.Arguments[i];
            VisitOperand(argument, node.Target!.GetParameterType(i), argument.Position);
        }
    }

    private static void RequireNumeric(Expression expression, SourcePosition position)
    {
        if (expression.ResultType is not (DataType.Int or DataType.Float))
        {
            throw TypeError(expression, "числовое значение", position);
        }
    }

    // Для оператора ошибка указывает на его знак, для аргумента вызова — на сам аргумент.
    private void VisitOperand(Expression expression, DataType expected, SourcePosition requiredAt)
    {
        expression.Accept(this);
        CheckType(expression, expected, requiredAt);
    }

    private static void CheckType(Expression expression, DataType expected, SourcePosition requiredAt)
    {
        if (expression.ResultType == expected)
        {
            return;
        }

        throw TypeError(expression, $"значение типа {DescribeType(expected)}", requiredAt);
    }

    // Для вызова процедуры указываем, какая функция не возвращает значение.
    private static SemanticException TypeError(Expression expression, string expected, SourcePosition position)
    {
        if (expression is CallExpression { ResultType: DataType.Void } call)
        {
            return new SemanticException($"{call.Callee} не возвращает значение", position);
        }

        return new SemanticException($"ожидается {expected}, получено значение типа {DescribeType(expression.ResultType)}", position);
    }

    private static string DescribeType(DataType type)
    {
        return type switch
        {
            DataType.Int => "int",
            DataType.Float => "float",
            DataType.Bool => "bool",
            _ => throw new InvalidOperationException("У значения нет типа, который можно назвать в сообщении об ошибке"),
        };
    }
}