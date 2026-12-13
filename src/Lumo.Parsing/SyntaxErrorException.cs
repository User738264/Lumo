using Lumo.Lexing;

namespace Lumo.Parsing;

/// <summary>Синтаксическая ошибка: исходный текст не соответствует грамматике языка.</summary>
public sealed class SyntaxErrorException : Exception
{
    public SyntaxErrorException()
    {
    }

    public SyntaxErrorException(string message)
        : base(message)
    {
    }

    public SyntaxErrorException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public SyntaxErrorException(string description, SourcePosition position)
        : base(position.FormatError(description))
    {
        Position = position;
    }

    public SourcePosition Position { get; }
}