using Lumo.Lexing;

namespace Lumo.Semantics;

/// <summary>
/// Накопитель нарушений правил семантики. Проходы не прерываются на первой ошибке, а записывают её сюда
/// и продолжают обход, поэтому после анализа известны нарушения из всех проходов сразу.
/// </summary>
public sealed class SemanticErrors
{
    private readonly List<Violation> _violations = [];

    /// <summary>Записывает нарушение, найденное в указанной позиции программы.</summary>
    public void Report(string description, SourcePosition position)
    {
        _violations.Add(new Violation(description, position));
    }

    /// <summary>
    /// Выбрасывает SemanticException для нарушения, которое стоит в тексте программы раньше остальных.
    /// Из нарушений в одной позиции выбирается то, которое записано первым. Если нарушений нет, ничего не делает.
    /// </summary>
    public void ThrowFirstIfAny()
    {
        Violation? first = _violations
            .OrderBy(violation => violation.Position.Line)
            .ThenBy(violation => violation.Position.Column)
            .FirstOrDefault();

        if (first is not null)
        {
            throw new SemanticException(first.Description, first.Position);
        }
    }

    private sealed record Violation(string Description, SourcePosition Position);
}