namespace Lumo.Ast;

/// <summary>Описания встроенных функций языка.</summary>
public static class BuiltinFunctions
{
    /// <summary>Функция ввода целого числа.</summary>
    public const string ReadInt = "read_int";

    /// <summary>Функция вывода целого числа; значения не возвращает.</summary>
    public const string PrintInt = "print_int";

    /// <summary>Функция ввода вещественного числа.</summary>
    public const string ReadFloat = "read_float";

    /// <summary>Функция вывода вещественного числа; значения не возвращает.</summary>
    public const string PrintFloat = "print_float";

    /// <summary>Функция вывода логического значения; значения не возвращает.</summary>
    public const string PrintBool = "print_bool";

    /// <summary>Явное преобразование целого числа в вещественное.</summary>
    public const string ToFloat = "to_float";

    /// <summary>Явное преобразование вещественного числа в целое с отбрасыванием дробной части.</summary>
    public const string ToInt = "to_int";

    /// <summary>Модуль целого числа.</summary>
    public const string Abs = "abs";

    /// <summary>Наименьшее из целых чисел; принимает одно или несколько аргументов.</summary>
    public const string Min = "min";

    /// <summary>Наибольшее из целых чисел; принимает одно или несколько аргументов.</summary>
    public const string Max = "max";

    /// <summary>Функция ввода строки.</summary>
    public const string ReadString = "read_string";

    /// <summary>Функция вывода строки; значения не возвращает.</summary>
    public const string PrintString = "print_string";

    /// <summary>Преобразование строки в целое число.</summary>
    public const string ParseInt = "parse_int";

    /// <summary>Преобразование строки в вещественное число.</summary>
    public const string ParseFloat = "parse_float";

    /// <summary>Преобразование числа в строку.</summary>
    public const string ToStringFunction = "to_string";

    /// <summary>Длина строки или массива.</summary>
    public const string Length = "len";

    /// <summary>Извлечение подстроки.</summary>
    public const string Substring = "substr";

    /// <summary>Копия массива.</summary>
    public const string Copy = "copy";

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
            [ReadString] = new(ReadString, 0, 0, DataType.String),
            [PrintString] = new(PrintString, 1, 1, DataType.Void, DataType.String),
            [ParseInt] = new(ParseInt, 1, 1, DataType.Int, DataType.String),
            [ParseFloat] = new(ParseFloat, 1, 1, DataType.Float, DataType.String),
            [ToStringFunction] = new(ToStringFunction, 1, 1, DataType.String),
            [Length] = new(Length, 1, 1, DataType.Int),
            [Substring] = new(Substring, 3, 3, DataType.String, DataType.String, DataType.Int, DataType.Int),
            [Copy] = new(Copy, 1, 1, DataType.Unknown),
            [Abs] = new(Abs, 1, 1, DataType.Int, DataType.Int),
            [Min] = new(Min, 1, null, DataType.Int, DataType.Int),
            [Max] = new(Max, 1, null, DataType.Int, DataType.Int),
        };

    /// <summary>Проверяет, что имя принадлежит встроенной функции.</summary>
    public static bool IsBuiltin(string name) => Functions.ContainsKey(name);

    /// <summary>Возвращает описание встроенной функции по имени.</summary>
    public static bool TryGet(string name, out BuiltinFunctionDescriptor descriptor)
    {
        return Functions.TryGetValue(name, out descriptor!);
    }
}