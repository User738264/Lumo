using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Объявление локальной переменной с обязательным начальным значением.</summary>
public sealed class VariableDeclarationStatement : Statement, IVariableDeclaration
{
    public VariableDeclarationStatement(string name, Expression initializer, SourcePosition position, DataType declaredType = DataType.Int)
        : base(position)
    {
        Name = name;
        DeclaredType = declaredType;
        Initializer = initializer;
    }

    public string Name { get; }

    public DataType DeclaredType { get; }

    public Expression Initializer { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}