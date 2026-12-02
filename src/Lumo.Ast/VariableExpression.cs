using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Чтение значения локальной переменной или параметра.</summary>
public sealed class VariableExpression : Expression
{
    public VariableExpression(string name, SourcePosition position)
        : base(position)
    {
        Name = name;
    }

    public string Name { get; }

    /// <summary>Объявление, к которому привязано имя. Вычисляется семантическим анализом, до него равно null.</summary>
    public IVariableDeclaration? Target { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}