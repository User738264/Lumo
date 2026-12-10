using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Вещественный литерал Lumo в формате IEEE 754 binary64.</summary>
public sealed class FloatLiteralExpression : Expression
{
    public FloatLiteralExpression(double value, SourcePosition position)
        : base(position)
    {
        Value = value;
    }

    public double Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}