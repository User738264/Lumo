using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Создание массива: по списку элементов или по длине.</summary>
public sealed class ArrayCreationExpression : Expression
{
    public ArrayCreationExpression(TypeReference type, IReadOnlyList<Expression> elements, SourcePosition position)
        : base(position)
    {
        ArrayType = type;
        Elements = elements;
    }

    public ArrayCreationExpression(TypeReference type, Expression length, SourcePosition position)
        : this(type, [], position)
    {
        Length = length;
    }

    public TypeReference ArrayType { get; }

    public IReadOnlyList<Expression> Elements { get; }

    public Expression? Length { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}