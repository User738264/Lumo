namespace Lumo.Ast;

/// <summary>Бинарные операторы языка: арифметические и операторы сравнения.</summary>
public enum BinaryOperator
{
    /// <summary>Сложение <c>+</c>.</summary>
    Add,

    /// <summary>Вычитание <c>-</c>.</summary>
    Subtract,

    /// <summary>Умножение <c>*</c>.</summary>
    Multiply,

    /// <summary>Деление нацело <c>/</c>.</summary>
    Divide,

    /// <summary>Остаток от деления <c>%</c>.</summary>
    Remainder,

    /// <summary>Равенство <c>==</c>.</summary>
    Equal,

    /// <summary>Неравенство <c>!=</c>.</summary>
    NotEqual,

    /// <summary>Строго меньше <c>&lt;</c>.</summary>
    Less,

    /// <summary>Меньше или равно <c>&lt;=</c>.</summary>
    LessEqual,

    /// <summary>Строго больше <c>&gt;</c>.</summary>
    Greater,

    /// <summary>Больше или равно <c>&gt;=</c>.</summary>
    GreaterEqual,
}