using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Именованный параметр функции с объявленным типом.</summary>
public sealed class Parameter : Declaration, IVariableDeclaration
{
    public Parameter(string name, SourcePosition position, TypeReference declaredType)
        : base(position)
    {
        Name = name;
        TypeAnnotation = declaredType;
    }

    public string Name { get; }

    public TypeReference TypeAnnotation { get; }

    public DataType DeclaredType => TypeAnnotation.ResolvedType;

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}