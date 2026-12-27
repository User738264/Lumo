using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Объявление локальной переменной с обязательным начальным значением.</summary>
public sealed class VariableDeclarationStatement : Statement, IVariableDeclaration
{
    public VariableDeclarationStatement(string name, Expression initializer, SourcePosition position, TypeReference declaredType)
        : base(position)
    {
        Name = name;
        TypeAnnotation = declaredType;
        Initializer = initializer;
    }

    public string Name { get; }

    public TypeReference TypeAnnotation { get; }

    public DataType DeclaredType => TypeAnnotation.ResolvedType;

    public Expression Initializer { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}