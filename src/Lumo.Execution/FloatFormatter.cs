using System.Globalization;

namespace Lumo.Execution;

/// <summary>
/// Запись числа float для встроенной функции print_float. Берётся кратчайшая запись, которую read_float читает
/// обратно в то же число. В отличие от записи .NET, мантисса всегда содержит десятичную точку, поэтому вещественное
/// число не похоже на целое (2.0, а не 2), а порядок записывается без ведущих нулей (1.5E-7, а не 1.5E-07).
/// Результат арифметики float всегда конечен: переполнение является ошибкой выполнения.
/// </summary>
internal static class FloatFormatter
{
    public static string Format(double value)
    {
        string text = value.ToString("R", CultureInfo.InvariantCulture);
        int exponentIndex = text.IndexOf('E', StringComparison.Ordinal);
        string mantissa = exponentIndex < 0 ? text : text[..exponentIndex];

        if (!mantissa.Contains('.', StringComparison.Ordinal))
        {
            mantissa += ".0";
        }

        return exponentIndex < 0 ? mantissa : mantissa + FormatExponent(text[exponentIndex..]);
    }

    // Порядок приходит из .NET в виде E+20 или E-07: знак сохраняется, ведущие нули отбрасываются.
    private static string FormatExponent(string exponent)
    {
        char sign = exponent[1];
        return $"E{sign}{exponent[2..].TrimStart('0')}";
    }
}