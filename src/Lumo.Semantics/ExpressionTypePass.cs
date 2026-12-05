using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Semantics;

/// <summary>
/// Проход по выражениям: записывает атрибут ResultType во все выражения, кроме вызовов,
/// и проверяет правила В1 и В2: там, где нужно число, стоит выражение типа int,
/// а в условии ветвления и цикла — выражение типа bool.
/// Типом вызова считается тот, что записал проход CallPass, поэтому CallPass должен выполниться раньше.
/// Выражения обходятся слева направо, поэтому об ошибках сообщается в порядке записи в программе.
/// </summary>
public sealed class ExpressionTypePass : AbstractPass
{
    public override void Visit(VariableDeclarationStatement node)
    {
        VisitOperand(node.Initializer, DataType.Int, node.Initializer.Position);
    }

    public override void Visit(AssignmentStatement node)
    {
        VisitOperand(node.Value, DataType.Int, node.Value.Position);
    }

    public override void Visit(ReturnStatement node)
    {
        if (node.Value is not null)
        {
            VisitOperand(node.Value, DataType.Int, node.Value.Position);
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
        node.ResultType = DataType.Int;
    }

    public override void Visit(IntLiteralExpression node)
    {
        node.ResultType = DataType.Int;
    }

    public override void Visit(BoolLiteralExpression node)
    {
        node.ResultType = DataType.Bool;
    }

    public override void Visit(UnaryExpression node)
    {
        VisitOperand(node.Operand, DataType.Int, node.Position);
        node.ResultType = DataType.Int;
    }

    public override void Visit(BinaryExpression node)
    {
        VisitOperand(node.Left, DataType.Int, node.Position);
        VisitOperand(node.Right, DataType.Int, node.Position);
        node.ResultType = node.Operator.IsComparison() ? DataType.Bool : DataType.Int;
    }

    public override void Visit(CallExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            VisitOperand(argument, DataType.Int, argument.Position);
        }
    }

    // Обходит выражение, а затем проверяет, что оно имеет нужный тип. Ошибка указывает на позицию того, кто это значение требует.
    private void VisitOperand(Expression expression, DataType expected, SourcePosition requiredAt)
    {
        expression.Accept(this);
        CheckType(expression, expected, requiredAt);
    }

    // Вызов процедуры значения не имеет, поэтому для него сообщение об ошибке своё.
    private static void CheckType(Expression expression, DataType expected, SourcePosition requiredAt)
    {
        if (expression.ResultType == expected)
        {
            return;
        }

        if (expression is CallExpression { ResultType: DataType.Void } call)
        {
            throw new SemanticException($"{call.Callee} не возвращает значение", requiredAt);
        }

        throw new SemanticException(
            $"ожидается значение типа {DescribeType(expected)}, получено значение типа {DescribeType(expression.ResultType)}",
            requiredAt);
    }

    private static string DescribeType(DataType type)
    {
        return type switch
        {
            DataType.Int => "int",
            DataType.Bool => "bool",
            _ => throw new InvalidOperationException("У значения нет типа, который можно назвать в сообщении об ошибке"),
        };
    }
}