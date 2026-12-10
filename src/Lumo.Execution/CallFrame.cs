namespace Lumo.Execution;

/// <summary>Локальные переменные одного вызова. Поиск идёт только по его вложенным блокам.</summary>
internal sealed class CallFrame
{
    private readonly Stack<Dictionary<string, RuntimeValue>> _scopes = new();

    public CallFrame()
    {
        EnterBlock();
    }

    public bool HasReturned { get; set; }

    /// <summary>Необработанный break или continue. Остальные инструкции тела цикла пропускаются, пока цикл его не обработает.</summary>
    public LoopJump PendingJump { get; set; }

    public void EnterBlock() => _scopes.Push(new Dictionary<string, RuntimeValue>(StringComparer.Ordinal));

    public void LeaveBlock() => _scopes.Pop();

    public void Declare(string name, RuntimeValue value) => _scopes.Peek().Add(name, value);

    public RuntimeValue Read(string name) => FindScope(name)[name];

    public void Assign(string name, RuntimeValue value) => FindScope(name)[name] = value;

    private Dictionary<string, RuntimeValue> FindScope(string name)
    {
        foreach (Dictionary<string, RuntimeValue> scope in _scopes)
        {
            if (scope.ContainsKey(name))
            {
                return scope;
            }
        }

        throw new InvalidOperationException($"Переменная '{name}' не объявлена");
    }
}