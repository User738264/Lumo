using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Запись вычисленного значения в уже объявленную переменную.</summary>
public sealed class AssignmentStatement : Statement
{
    public AssignmentStatement(string name, Expression value, SourcePosition position)
        : base(position)
    {
        Name = name;
        Value = value;
    }

    public string Name { get; }

    public Expression Value { get; }

    /// <summary>Объявление, к которому привязано имя слева от «=». Вычисляется семантическим анализом, до него равно null.</summary>
    public IVariableDeclaration? Target { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}