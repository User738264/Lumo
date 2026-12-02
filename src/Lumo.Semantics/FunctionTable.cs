using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Функции программы по именам. Заполняется проходом FunctionTablePass,
/// а затем читается проходами, которые разбирают вызовы.
/// </summary>
public sealed class FunctionTable
{
    private readonly Dictionary<string, FunctionDeclaration> _functions = new(StringComparer.Ordinal);

    /// <summary>Добавляет функцию. Возвращает false, если функция с таким именем уже есть.</summary>
    public bool TryAdd(FunctionDeclaration function)
    {
        return _functions.TryAdd(function.Name, function);
    }

    /// <summary>Возвращает функцию по имени или null, если такой функции нет.</summary>
    public FunctionDeclaration? Find(string name)
    {
        return _functions.TryGetValue(name, out FunctionDeclaration? function) ? function : null;
    }
}