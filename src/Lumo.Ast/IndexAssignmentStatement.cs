using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Запись по индексу в существующий массив.</summary>
public sealed class IndexAssignmentStatement : Statement
{
    public IndexAssignmentStatement(IndexExpression target, Expression value)
        : base(target.Position)
    {
        Target = target;
        Value = value;
    }

    public IndexExpression Target { get; }

    public Expression Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}