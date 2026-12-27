namespace Lumo.Ast;

/// <summary>
/// Сигнатура встроенной функции. У min и max один тип применяется ко всем аргументам.
/// </summary>
public sealed record BuiltinFunctionDescriptor(
    string Name,
    int MinimumArgumentCount,
    int? MaximumArgumentCount,
    DataType ReturnType,
    DataType ParameterType = DataType.Unknown,
    params IReadOnlyList<DataType> RemainingParameterTypes) : IFunctionSignature
{
    public DataType GetParameterType(int index)
    {
        return index == 0 || RemainingParameterTypes.Count == 0 ? ParameterType : RemainingParameterTypes[index - 1];
    }

    /// <summary>Проверяет, что функцию можно вызвать с указанным числом аргументов.</summary>
    public bool AcceptsArgumentCount(int count)
    {
        return count >= MinimumArgumentCount && (MaximumArgumentCount is null || count <= MaximumArgumentCount);
    }
}