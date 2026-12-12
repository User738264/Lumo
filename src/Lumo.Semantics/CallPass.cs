using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Проход по вызовам: проверяет правила Ф4–Ф6 (запрет вызова main, существование функции,
/// число аргументов) и записывает в узел вызова сигнатуру функции.
/// Если функция не найдена или число аргументов неверно, сигнатура остаётся пустой.
/// Требует таблицу функций, заполненную проходом FunctionTablePass.
/// </summary>
public sealed class CallPass : AbstractPass
{
    private readonly FunctionTable _functions;

    public CallPass(FunctionTable functions, SemanticErrors errors)
        : base(errors)
    {
        _functions = functions;
    }

    public override void Visit(CallExpression node)
    {
        if (node.Callee == EntryPoint.Name)
        {
            Errors.Report($"точку входа {EntryPoint.Name} нельзя вызывать явно", node.Position);
        }

        node.Target = FindSignature(node);
        base.Visit(node);
    }

    // Возвращает сигнатуру вызываемой функции или null, если вызов нарушает правила Ф5 или Ф6.
    private IFunctionSignature? FindSignature(CallExpression call)
    {
        if (BuiltinFunctions.TryGet(call.Callee, out BuiltinFunctionDescriptor descriptor))
        {
            return CheckBuiltinArgumentCount(call, descriptor) ? descriptor : null;
        }

        FunctionDeclaration? function = _functions.Find(call.Callee);
        if (function is null)
        {
            Errors.Report($"неизвестная функция '{call.Callee}'", call.Position);
            return null;
        }

        if (call.Arguments.Count != function.Parameters.Count)
        {
            Errors.Report($"функция {call.Callee} ожидает аргументов: {function.Parameters.Count}", call.Position);
            return null;
        }

        return function;
    }

    private bool CheckBuiltinArgumentCount(CallExpression call, BuiltinFunctionDescriptor descriptor)
    {
        if (descriptor.AcceptsArgumentCount(call.Arguments.Count))
        {
            return true;
        }

        if (descriptor.MaximumArgumentCount is null)
        {
            string minimum = descriptor.MinimumArgumentCount == 1 ? "один" : descriptor.MinimumArgumentCount.ToString();
            Errors.Report($"функция {call.Callee} ожидает хотя бы {minimum} аргумент", call.Position);
            return false;
        }

        string expected = descriptor.MaximumArgumentCount == descriptor.MinimumArgumentCount
            ? descriptor.MinimumArgumentCount.ToString()
            : $"хотя бы {descriptor.MinimumArgumentCount}";
        Errors.Report($"функция {call.Callee} ожидает аргументов: {expected}", call.Position);
        return false;
    }
}