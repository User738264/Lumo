using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Execution;

/// <summary>Массив времени выполнения с фиксированной длиной и однотипными элементами.</summary>
internal sealed class RuntimeArray
{
    private readonly Array _items;

    public RuntimeArray(DataType type, long length, SourcePosition position)
    {
        if (length < 0 || length > Array.MaxLength)
        {
            throw new RuntimeErrorException("недопустимая длина массива", position);
        }

        Type = type;
        try
        {
            _items = type switch
            {
                DataType.IntArray => new long[(int)length],
                DataType.FloatArray => new double[(int)length],
                DataType.BoolArray => new bool[(int)length],
                DataType.StringArray => new string?[(int)length],
                _ => throw new InvalidOperationException("Ожидается тип массива"),
            };
        }
        catch (OutOfMemoryException)
        {
            throw new RuntimeErrorException("недостаточно памяти для массива", position);
        }
    }

    private RuntimeArray(DataType type, Array items)
    {
        Type = type;
        _items = items;
    }

    public DataType Type { get; }

    public int Length => _items.Length;

    public RuntimeValue this[int index]
    {
        get => _items switch
        {
            long[] integers => new RuntimeValue(integers[index]),
            double[] numbers => new RuntimeValue(numbers[index]),
            bool[] flags => new RuntimeValue(flags[index]),
            string[] strings => new RuntimeValue(strings[index] ?? string.Empty),
            _ => throw new InvalidOperationException("Неизвестный тип массива"),
        };

        set
        {
            switch (_items)
            {
                case long[] integers:
                    integers[index] = value.AsInt;
                    break;
                case double[] numbers:
                    numbers[index] = value.AsFloat;
                    break;
                case bool[] flags:
                    flags[index] = value.AsBool;
                    break;
                case string[] strings:
                    strings[index] = value.AsString;
                    break;
            }
        }
    }

    public int CheckIndex(long index, SourcePosition position)
    {
        if (index < 0 || index >= Length)
        {
            throw new RuntimeErrorException("индекс за границами массива", position);
        }

        return (int)index;
    }

    public RuntimeArray Copy(SourcePosition position)
    {
        try
        {
            return new RuntimeArray(Type, (Array)_items.Clone());
        }
        catch (OutOfMemoryException)
        {
            throw new RuntimeErrorException("недостаточно памяти для массива", position);
        }
    }
}