using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Досрочный выход из ближайшего охватывающего цикла. Позиция узла — позиция слова break.</summary>
public sealed class BreakStatement : Statement
{
    public BreakStatement(SourcePosition position)
        : base(position)
    {
    }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}