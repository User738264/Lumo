namespace Lumo.Ast;

/// <summary>Описания встроенных функций языка.</summary>
public static class BuiltinFunctions
{
    /// <summary>Функция ввода целого числа.</summary>
    public const string ReadInt = "read_int";

    /// <summary>Функция вывода целого числа; значения не возвращает.</summary>
    public const string PrintInt = "print_int";

    public const string ReadFloat = "read_float";

    public const string PrintFloat = "print_float";

    public const string PrintBool = "print_bool";

    public const string ToFloat = "to_float";

    public const string ToInt = "to_int";

    public const string Abs = "abs";

    public const string Min = "min";

    public const string Max = "max";

    private static readonly IReadOnlyDictionary<string, BuiltinFunctionDescriptor> Functions =
        new Dictionary<string, BuiltinFunctionDescriptor>(StringComparer.Ordinal)
        {
            [ReadInt] = new(ReadInt, 0, 0, DataType.Int),
            [ReadFloat] = new(ReadFloat, 0, 0, DataType.Float),
            [PrintInt] = new(PrintInt, 1, 1, DataType.Void, DataType.Int),
            [PrintFloat] = new(PrintFloat, 1, 1, DataType.Void, DataType.Float),
            [PrintBool] = new(PrintBool, 1, 1, DataType.Void, DataType.Bool),
            [ToFloat] = new(ToFloat, 1, 1, DataType.Float, DataType.Int),
            [ToInt] = new(ToInt, 1, 1, DataType.Int, DataType.Float),
            [Abs] = new(Abs, 1, 1, DataType.Int, DataType.Int),
            [Min] = new(Min, 1, null, DataType.Int, DataType.Int),
            [Max] = new(Max, 1, null, DataType.Int, DataType.Int),
        };

    public static bool IsBuiltin(string name) => Functions.ContainsKey(name);

    public static bool TryGet(string name, out BuiltinFunctionDescriptor descriptor)
    {
        return Functions.TryGetValue(name, out descriptor!);
    }
}