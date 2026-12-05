using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Логический литерал true или false.</summary>
public sealed class BoolLiteralExpression : Expression
{
    public BoolLiteralExpression(bool value, SourcePosition position)
        : base(position)
    {
        Value = value;
    }

    /// <summary>Значение литерала.</summary>
    public bool Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}