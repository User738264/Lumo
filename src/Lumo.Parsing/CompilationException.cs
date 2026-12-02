using Lumo.Lexing;

namespace Lumo.Parsing;

/// <summary>Синтаксическая ошибка: исходный текст не соответствует грамматике языка.</summary>
public sealed class CompilationException : Exception
{
    public CompilationException()
    {
    }

    public CompilationException(string message)
        : base(message)
    {
    }

    public CompilationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public CompilationException(string description, SourcePosition position)
        : base(position.FormatError(description))
    {
        Position = position;
    }

    public SourcePosition Position { get; }
}