namespace Lumo.Ast;

/// <summary>Типы результата и аргументов встроенной или пользовательской функции.</summary>
public interface IFunctionSignature
{
    DataType ReturnType { get; }

    DataType GetParameterType(int index);
}