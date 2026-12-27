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

    String,
    IntArray,
    FloatArray,
    BoolArray,
    StringArray,
}