using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>
/// Ветвление (правило if_statement). Ветка else необязательна и является блоком либо вложенным ветвлением.
/// Позиция узла — позиция слова if.
/// </summary>
public sealed class IfStatement : Statement
{
    public IfStatement(Expression condition, BlockStatement thenBranch, Statement? elseBranch, SourcePosition position)
        : base(position)
    {
        Condition = condition;
        ThenBranch = thenBranch;
        ElseBranch = elseBranch;
    }

    /// <summary>Условие; выполняется ветка then, если оно истинно.</summary>
    public Expression Condition { get; }

    /// <summary>Ветка, выполняемая при истинном условии.</summary>
    public BlockStatement ThenBranch { get; }

    /// <summary>Ветка else: блок или вложенный IfStatement. Равна null, если ветки else нет.</summary>
    public Statement? ElseBranch { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}