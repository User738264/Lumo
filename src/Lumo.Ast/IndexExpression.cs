using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Чтение элемента массива по индексу.</summary>
public sealed class IndexExpression : Expression
{
    public IndexExpression(Expression array, Expression index, SourcePosition position)
        : base(position)
    {
        Array = array;
        Index = index;
    }

    public Expression Array { get; }

    public Expression Index { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}