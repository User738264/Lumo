using Lumo.Lexing;

namespace Lumo.Semantics;

/// <summary>Семантическая ошибка: программа разобрана, но нарушает правила языка и не может быть выполнена.</summary>
public sealed class SemanticException : Exception
{
    public SemanticException()
    {
    }

    public SemanticException(string message)
        : base(message)
    {
    }

    public SemanticException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public SemanticException(string description, SourcePosition position)
        : base(position.FormatError(description))
    {
        Position = position;
    }

    public SourcePosition Position { get; }
}