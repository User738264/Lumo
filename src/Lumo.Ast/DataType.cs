namespace Lumo.Ast;

/// <summary>Тип значения выражения. Вычисляется семантическим анализом.</summary>
public enum DataType
{
    /// <summary>Тип ещё не вычислен: семантический анализ не выполнялся.</summary>
    Unknown,

    /// <summary>Знаковое 64-битное целое число.</summary>
    Int,

    /// <summary>Значения нет: так вызов процедуры отличается от вызова функции с результатом.</summary>
    Void,
}