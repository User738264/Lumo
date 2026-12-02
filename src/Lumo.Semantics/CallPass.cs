using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Проход по вызовам: проверяет правила Ф4–Ф6 (запрет вызова main, существование функции,
/// число аргументов) и записывает в узел вызова атрибут ResultType по описанию вызываемой функции.
/// Требует таблицу функций, заполненную проходом FunctionTablePass.
/// </summary>
public sealed class CallPass : AbstractPass
{
    private readonly FunctionTable _functions;

    public CallPass(FunctionTable functions)
    {
        _functions = functions;
    }

    public override void Visit(CallExpression node)
    {
        if (node.Callee == EntryPoint.Name)
        {
            throw new SemanticException($"точку входа {EntryPoint.Name} нельзя вызывать явно", node.Position);
        }

        if (BuiltinFunctions.TryGet(node.Callee, out BuiltinFunctionDescriptor descriptor))
        {
            CheckBuiltinArgumentCount(node, descriptor);
            node.ResultType = descriptor.ReturnsValue ? DataType.Int : DataType.Void;
        }
        else
        {
            FunctionDeclaration function = FindFunction(node);
            node.ResultType = function.ReturnsValue ? DataType.Int : DataType.Void;
        }

        base.Visit(node);
    }

    private static void CheckBuiltinArgumentCount(CallExpression call, BuiltinFunctionDescriptor descriptor)
    {
        if (descriptor.AcceptsArgumentCount(call.Arguments.Count))
        {
            return;
        }

        if (descriptor.MaximumArgumentCount is null)
        {
            string minimum = descriptor.MinimumArgumentCount == 1 ? "один" : descriptor.MinimumArgumentCount.ToString();
            throw new SemanticException($"функция {call.Callee} ожидает хотя бы {minimum} аргумент", call.Position);
        }

        string expected = descriptor.MaximumArgumentCount == descriptor.MinimumArgumentCount
            ? descriptor.MinimumArgumentCount.ToString()
            : $"хотя бы {descriptor.MinimumArgumentCount}";
        throw new SemanticException($"функция {call.Callee} ожидает аргументов: {expected}", call.Position);
    }

    // Находит объявленную функцию и проверяет, что число аргументов равно числу её параметров.
    private FunctionDeclaration FindFunction(CallExpression call)
    {
        FunctionDeclaration? function = _functions.Find(call.Callee);
        if (function is null)
        {
            throw new SemanticException($"неизвестная функция '{call.Callee}'", call.Position);
        }

        if (call.Arguments.Count != function.Parameters.Count)
        {
            throw new SemanticException($"функция {call.Callee} ожидает аргументов: {function.Parameters.Count}", call.Position);
        }

        return function;
    }
}