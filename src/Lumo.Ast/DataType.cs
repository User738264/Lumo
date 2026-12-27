namespace Lumo.Ast;

/// <summary>Тип значения выражения. Вычисляется семантическим анализом.</summary>
public enum DataType
{
    /// <summary>Тип ещё не вычислен: семантический анализ не выполнялся.</summary>
    Unknown,

    /// <summary>Знаковое 64-битное целое число.</summary>
    Int,

    /// <summary>Конечное 64-битное число с плавающей точкой (IEEE 754 binary64).</summary>
    Float,

    /// <summary>Логическое значение true или false.</summary>
    Bool,

    /// <summary>Значения нет: так вызов процедуры отличается от вызова функции с результатом.</summary>
    Void,

    /// <summary>Неизменяемая строка.</summary>
    String,

    /// <summary>Одномерный массив целых чисел.</summary>
    IntArray,

    /// <summary>Одномерный массив чисел с плавающей точкой.</summary>
    FloatArray,

    /// <summary>Одномерный массив логических значений.</summary>
    BoolArray,

    /// <summary>Одномерный массив строк.</summary>
    StringArray,
}