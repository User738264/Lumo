namespace Lumo.Ast;

/// <summary>Объявление, которое вводит имя переменной: параметр функции или локальная переменная.</summary>
public interface IVariableDeclaration
{
    /// <summary>Объявляемое имя.</summary>
    string Name { get; }

    DataType DeclaredType { get; }
}