using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Цикл с предусловием (правило while_statement). Позиция узла — позиция слова while.</summary>
public sealed class WhileStatement : Statement
{
    public WhileStatement(Expression condition, BlockStatement body, SourcePosition position)
        : base(position)
    {
        Condition = condition;
        Body = body;
    }

    /// <summary>Условие, которое проверяется перед каждой итерацией.</summary>
    public Expression Condition { get; }

    /// <summary>Тело цикла.</summary>
    public BlockStatement Body { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}