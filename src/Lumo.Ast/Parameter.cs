using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Именованный параметр функции с объявленным типом.</summary>
public sealed class Parameter : Declaration, IVariableDeclaration
{
    public Parameter(string name, SourcePosition position, DataType declaredType)
        : base(position)
    {
        Name = name;
        DeclaredType = declaredType;
    }

    public string Name { get; }

    public DataType DeclaredType { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}