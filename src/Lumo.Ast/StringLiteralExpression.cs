using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Значение строки после обработки escape-последовательностей.</summary>
public sealed class StringLiteralExpression : Expression
{
    public StringLiteralExpression(string value, SourcePosition position)
        : base(position)
    {
        Value = value;
    }

    public string Value { get; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}