using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>У встроенного типа значение известно сразу, у имени массива его определяет семантический анализ.</summary>
public sealed class TypeReference
{
    public TypeReference(string name, SourcePosition position)
    {
        Name = name;
        Position = position;
    }

    private TypeReference(DataType type)
    {
        ResolvedType = type;
    }

    public string? Name { get; }

    public SourcePosition Position { get; }

    public DataType ResolvedType { get; set; }

    public static implicit operator TypeReference(DataType type) => new(type);
}