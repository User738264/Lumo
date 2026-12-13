using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Функции программы по именам. Заполняется проходом FunctionTablePass,
/// а затем читается проходами, которые разбирают вызовы.
/// </summary>
public sealed class FunctionTable
{
    private readonly Dictionary<string, FunctionDeclaration> _functions = new(StringComparer.Ordinal);

    private readonly HashSet<string> _conflictingNames = new(StringComparer.Ordinal);

    /// <summary>Отмечает имя, объявление которого нарушает правило Ф1 или Ф2.</summary>
    public void MarkConflicting(string name)
    {
        _conflictingNames.Add(name);
    }

    /// <summary>Сообщает, что по имени нельзя однозначно определить вызываемую функцию.</summary>
    public bool IsConflicting(string name)
    {
        return _conflictingNames.Contains(name);
    }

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