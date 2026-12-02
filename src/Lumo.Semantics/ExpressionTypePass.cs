using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Semantics;

/// <summary>
/// Проход по выражениям: записывает атрибут ResultType во все выражения, кроме вызовов,
/// и проверяет правило В1: там, где нужно число, нельзя использовать вызов процедуры.
/// Типом вызова считается тот, что записал проход CallPass, поэтому CallPass должен выполниться раньше.
/// Выражения обходятся слева направо, поэтому об ошибках сообщается в порядке записи в программе.
/// </summary>
public sealed class ExpressionTypePass : AbstractPass
{
    public override void Visit(VariableDeclarationStatement node)
    {
        VisitValue(node.Initializer, node.Initializer.Position);
    }

    public override void Visit(AssignmentStatement node)
    {
        VisitValue(node.Value, node.Value.Position);
    }

    public override void Visit(ReturnStatement node)
    {
        if (node.Value is not null)
        {
            VisitValue(node.Value, node.Value.Position);
        }
    }

    public override void Visit(VariableExpression node)
    {
        node.ResultType = DataType.Int;
    }

    public override void Visit(IntLiteralExpression node)
    {
        node.ResultType = DataType.Int;
    }

    public override void Visit(UnaryExpression node)
    {
        VisitValue(node.Operand, node.Position);
        node.ResultType = DataType.Int;
    }

    public override void Visit(BinaryExpression node)
    {
        VisitValue(node.Left, node.Position);
        VisitValue(node.Right, node.Position);
        node.ResultType = DataType.Int;
    }

    public override void Visit(CallExpression node)
    {
        foreach (Expression argument in node.Arguments)
        {
            VisitValue(argument, argument.Position);
        }
    }

    // Обходит выражение, а затем проверяет, что оно даёт значение. Ошибка указывает на позицию того, кто это значение требует.
    private void VisitValue(Expression expression, SourcePosition requiredAt)
    {
        expression.Accept(this);
        if (expression is CallExpression { ResultType: DataType.Void } call)
        {
            throw new SemanticException($"{call.Callee} не возвращает значение", requiredAt);
        }
    }
}