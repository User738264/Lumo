using System.Globalization;

namespace Lumo.Execution;

/// <summary>
/// Запись числа float для встроенной функции print_float. Берутся цифры кратчайшей записи, которую read_float читает
/// обратно в то же число, а их расположение определяет сама функция и не зависит от версии .NET.
/// Число с модулем меньше 1e-4 или не меньше 1e17 записывается с показателем: одна цифра перед точкой,
/// знак порядка и порядок без ведущих нулей (1.5E-7). Остальные числа записываются без показателя.
/// Запись всегда содержит десятичную точку, поэтому число не похоже на целое (2.0, а не 2).
/// Результат арифметики float всегда конечен: переполнение является ошибкой выполнения.
/// </summary>
internal static class FloatFormatter
{
    // Порядок первой значащей цифры, при котором показатель не нужен: от 1e-4 до 1e17 не включая.
    private const int MinPlainExponent = -4;
    private const int MaxPlainExponent = 16;

    public static string Format(double value)
    {
        string text = value.ToString("R", CultureInfo.InvariantCulture);
        string sign = text.StartsWith('-') ? "-" : string.Empty;
        (string digits, int exponent) = ParseDigits(text.TrimStart('-'));
        if (digits == "0")
        {
            return sign + "0.0";
        }

        if (exponent is < MinPlainExponent or > MaxPlainExponent)
        {
            string fraction = digits.Length > 1 ? digits[1..] : "0";
            char exponentSign = exponent < 0 ? '-' : '+';
            return $"{sign}{digits[0]}.{fraction}E{exponentSign}{Math.Abs(exponent).ToString(CultureInfo.InvariantCulture)}";
        }

        if (exponent < 0)
        {
            return $"{sign}0.{new string('0', -exponent - 1)}{digits}";
        }

        int integerLength = exponent + 1;
        return digits.Length > integerLength
            ? $"{sign}{digits[..integerLength]}.{digits[integerLength..]}"
            : $"{sign}{digits.PadRight(integerLength, '0')}.0";
    }

    // Разбирает запись .NET (123.45, 1E+20, 1.5E-07) на значащие цифры без ведущих и завершающих нулей
    // и порядок первой цифры: для 0.0001 это цифры "1" и порядок -4. Для нуля возвращает цифры "0".
    private static (string Digits, int Exponent) ParseDigits(string text)
    {
        int exponentIndex = text.IndexOf('E', StringComparison.Ordinal);
        string mantissa = exponentIndex < 0 ? text : text[..exponentIndex];
        int exponent = exponentIndex < 0 ? 0 : int.Parse(text[(exponentIndex + 1)..], CultureInfo.InvariantCulture);

        int pointIndex = mantissa.IndexOf('.', StringComparison.Ordinal);
        int integerLength = pointIndex < 0 ? mantissa.Length : pointIndex;
        string allDigits = mantissa.Replace(".", string.Empty, StringComparison.Ordinal);

        string significant = allDigits.TrimStart('0');
        if (significant.Length == 0)
        {
            return ("0", 0);
        }

        int leadingZeros = allDigits.Length - significant.Length;
        return (significant.TrimEnd('0'), integerLength - leadingZeros - 1 + exponent);
    }
}