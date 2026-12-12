using Lumo.Ast;

namespace Lumo.Semantics.UnitTests.Helpers;

/// <summary>
///  Проход, который ничего не проверяет и запоминает типы посещённых узлов.
///  Нужен тестам, чтобы проверить порядок обхода дерева по умолчанию.
/// </summary>
public sealed class RecordingPass : AbstractPass
{
    // Типы узлов в порядке посещения.
    private readonly List<string> _visited = [];

    public RecordingPass()
        : base(new SemanticErrors())
    {
    }

    public IReadOnlyList<string> Visited => _visited;

    public override void Visit(ProgramNode node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(FunctionDeclaration node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(Parameter node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(BlockStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(ExpressionStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(VariableDeclarationStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(AssignmentStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(ReturnStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(IfStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(WhileStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(ForStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(BreakStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(ContinueStatement node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(FloatLiteralExpression node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(BoolLiteralExpression node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(VariableExpression node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(IntLiteralExpression node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(UnaryExpression node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(BinaryExpression node)
    {
        Record(node);
        base.Visit(node);
    }

    public override void Visit(CallExpression node)
    {
        Record(node);
        base.Visit(node);
    }

    private void Record(AstNode node)
    {
        _visited.Add(node.GetType().Name);
    }
}