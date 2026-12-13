using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Проход по вызовам: проверяет правила Ф4–Ф6 (запрет вызова main, существование функции,
/// число аргументов) и записывает в узел вызова сигнатуру функции.
/// Если функция не найдена, число аргументов неверно или объявление имени нарушает правило Ф1 или Ф2,
/// сигнатура остаётся пустой.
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

    // Возвращает сигнатуру вызываемой функции или null, если вызов нарушает правила Ф5 или Ф6
    // либо вызываемую функцию нельзя определить однозначно.
    private IFunctionSignature? FindSignature(CallExpression call)
    {
        // Нарушение в объявлении уже записано. Проверка вызова по одному из объявлений породила бы новые нарушения.
        if (_functions.IsConflicting(call.Callee))
        {
            return null;
        }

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

        // Функции с переменным числом аргументов требуют хотя бы один, остальные — точное число.
        string expected = descriptor.MaximumArgumentCount is null
            ? "хотя бы один аргумент"
            : $"аргументов: {descriptor.MinimumArgumentCount}";
        Errors.Report($"функция {call.Callee} ожидает {expected}", call.Position);
        return false;
    }
}