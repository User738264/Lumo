namespace Lumo.Ast;

/// <summary>Соответствие между типом элемента и типом массива.</summary>
public static class ArrayTypes
{
    public static DataType ArrayOf(this DataType element)
    {
        return element switch
        {
            DataType.Int => DataType.IntArray,
            DataType.Float => DataType.FloatArray,
            DataType.Bool => DataType.BoolArray,
            DataType.String => DataType.StringArray,
            _ => throw new ArgumentOutOfRangeException(nameof(element)),
        };
    }

    public static DataType ElementType(this DataType type)
    {
        return type switch
        {
            DataType.IntArray => DataType.Int,
            DataType.FloatArray => DataType.Float,
            DataType.BoolArray => DataType.Bool,
            DataType.StringArray => DataType.String,
            _ => DataType.Unknown,
        };
    }
}