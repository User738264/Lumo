namespace Lumo.Ast;

public sealed record BuiltinFunctionDescriptor(
    string Name,
    int MinimumArgumentCount,
    int? MaximumArgumentCount,
    DataType ReturnType,
    DataType ParameterType = DataType.Void) : IFunctionSignature
{
    // Для min и max один тип применяется ко всем аргументам. Число аргументов уже проверено.
    public DataType GetParameterType(int index) => ParameterType;

    public bool AcceptsArgumentCount(int count)
    {
        return count >= MinimumArgumentCount && (MaximumArgumentCount is null || count <= MaximumArgumentCount);
    }
}