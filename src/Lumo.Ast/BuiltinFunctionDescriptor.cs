namespace Lumo.Ast;

/// <summary>
/// Описание встроенной функции: допустимое число аргументов и типы. Все аргументы функции имеют один тип ParameterType,
/// у функций без параметров он остаётся Unknown и не используется.
/// </summary>
public sealed record BuiltinFunctionDescriptor(
    string Name,
    int MinimumArgumentCount,
    int? MaximumArgumentCount,
    DataType ReturnType,
    DataType ParameterType = DataType.Unknown) : IFunctionSignature
{
    // Для min и max один тип применяется ко всем аргументам. Число аргументов уже проверено.
    public DataType GetParameterType(int index) => ParameterType;

    /// <summary>Проверяет, что функцию можно вызвать с указанным числом аргументов.</summary>
    public bool AcceptsArgumentCount(int count)
    {
        return count >= MinimumArgumentCount && (MaximumArgumentCount is null || count <= MaximumArgumentCount);
    }
}