using Lumo.Ast;

namespace Lumo.Execution;

/// <summary>Значение в стеке выражений и в кадре функции. Тип сохраняется при передаче и возврате.</summary>
internal readonly struct RuntimeValue
{
    private readonly long _integer;
    private readonly double _floating;
    private readonly bool _boolean;
    private readonly object? _reference;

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

    public RuntimeValue(string value)
    {
        Type = DataType.String;
        _reference = value;
    }

    public RuntimeValue(RuntimeArray array)
    {
        Type = array.Type;
        _reference = array;
    }

    public DataType Type { get; }

    public string AsString => _reference as string ?? throw new InvalidOperationException("Ожидается string");

    public RuntimeArray AsArray => _reference as RuntimeArray ?? throw new InvalidOperationException("Ожидается массив");

    public long AsInt => Type == DataType.Int ? _integer : throw new InvalidOperationException("Ожидается int");

    public double AsFloat => Type == DataType.Float ? _floating : throw new InvalidOperationException("Ожидается float");

    public bool AsBool => Type == DataType.Bool ? _boolean : throw new InvalidOperationException("Ожидается bool");
}