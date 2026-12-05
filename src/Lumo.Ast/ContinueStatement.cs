using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Переход к следующей итерации ближайшего охватывающего цикла. Позиция узла — позиция слова continue.</summary>
public sealed class ContinueStatement : Statement
{
    public ContinueStatement(SourcePosition position)
        : base(position)
    {
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}