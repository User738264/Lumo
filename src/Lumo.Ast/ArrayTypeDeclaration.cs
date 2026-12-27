using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Объявление имени одномерного массива.</summary>
public sealed class ArrayTypeDeclaration : Declaration
{
    public ArrayTypeDeclaration(string name, DataType elementType, SourcePosition namePosition)
        : base(namePosition)
    {
        Name = name;
        ElementType = elementType;
    }

    public string Name { get; }

    public DataType ElementType { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}