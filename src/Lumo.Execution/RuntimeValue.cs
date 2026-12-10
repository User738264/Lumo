using Lumo.Ast;

namespace Lumo.Execution;

/// <summary>Значение в стеке выражений и в кадре функции. Тип сохраняется при передаче и возврате.</summary>
internal readonly struct RuntimeValue
{
    private readonly long _integer;
    private readonly double _floating;
    private readonly bool _boolean;

    public RuntimeValue(long value)
    {
        Type = DataType.Int;
        _integer = value;
    }

    public RuntimeValue(double value)
    {
        Type = DataType.Float;
        _floating = value;
    }

    public RuntimeValue(bool value)
    {
        Type = DataType.Bool;
        _boolean = value;
    }

    public DataType Type { get; }

    public long AsInt => Type == DataType.Int ? _integer : throw new InvalidOperationException("Ожидается int");

    public double AsFloat => Type == DataType.Float ? _floating : throw new InvalidOperationException("Ожидается float");

    public bool AsBool => Type == DataType.Bool ? _boolean : throw new InvalidOperationException("Ожидается bool");
}