using Lumo.Lexing;

namespace Lumo.Ast;

/// <summary>Вызов функции (правило call_suffix после имени в primary_expression). Позиция узла — позиция имени функции.</summary>
public sealed class CallExpression : Expression
{
    public CallExpression(string callee, IReadOnlyList<Expression> arguments, SourcePosition position)
        : base(position)
    {
        Callee = callee;
        Arguments = arguments;
    }

    /// <summary>Имя вызываемой функции.</summary>
    public string Callee { get; }

    /// <summary>Аргументы вызова в порядке записи.</summary>
    public IReadOnlyList<Expression> Arguments { get; }

    /// <summary>Сигнатура, найденная при проверке имени и числа аргументов.</summary>
    public IFunctionSignature? Target { get; set; }

    public override void Accept(IAstVisitor visitor)
    {
        visitor.Visit(this);
    }
}