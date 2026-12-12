using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Проход по циклам: проверяет правило Ц1 — break и continue допустимы только внутри тела цикла.
/// Ведёт счётчик вложенности циклов. Функции объявляются только на верхнем уровне, поэтому
/// при входе в любую функцию счётчик равен нулю и вызов из цикла не делает break допустимым в вызываемой функции.
/// </summary>
public sealed class LoopPass : AbstractPass
{
    private int _loopDepth;

    public LoopPass(SemanticErrors errors)
        : base(errors)
    {
    }

    public override void Visit(WhileStatement node)
    {
        ++_loopDepth;
        base.Visit(node);
        --_loopDepth;
    }

    public override void Visit(ForStatement node)
    {
        ++_loopDepth;
        base.Visit(node);
        --_loopDepth;
    }

    public override void Visit(BreakStatement node)
    {
        RequireLoop("break", node);
    }

    public override void Visit(ContinueStatement node)
    {
        RequireLoop("continue", node);
    }

    private void RequireLoop(string keyword, Statement statement)
    {
        if (_loopDepth == 0)
        {
            Errors.Report($"{keyword} допустим только внутри цикла", statement.Position);
        }
    }
}