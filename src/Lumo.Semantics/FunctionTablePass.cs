using Lumo.Ast;
using Lumo.Lexing;

namespace Lumo.Semantics;

/// <summary>
/// Проход по объявлениям функций: собирает таблицу функций и проверяет правила Ф1–Ф3
/// (уникальность имён, запрет переопределять встроенные функции, корректная точка входа).
/// Тела функций не обходит.
/// </summary>
public sealed class FunctionTablePass : AbstractPass
{
    private readonly FunctionTable _functions;

    public FunctionTablePass(FunctionTable functions)
    {
        _functions = functions;
    }

    public override void Visit(ProgramNode node)
    {
        foreach (FunctionDeclaration function in node.Functions)
        {
            Declare(function);
        }

        CheckEntryPoint(node);
    }

    private void Declare(FunctionDeclaration function)
    {
        if (BuiltinFunctions.IsBuiltin(function.Name))
        {
            throw new SemanticException($"нельзя изменить объявление встроенной функции '{function.Name}'", function.NamePosition);
        }

        if (!_functions.TryAdd(function))
        {
            throw new SemanticException($"повторное объявление функции '{function.Name}'", function.NamePosition);
        }
    }

    private void CheckEntryPoint(ProgramNode program)
    {
        FunctionDeclaration? main = _functions.Find(EntryPoint.Name);
        if (main is null)
        {
            SourcePosition position = program.Functions.Count > 0 ? program.Functions[0].NamePosition : program.Position;
            throw new SemanticException($"ожидается функция {EntryPoint.Name}", position);
        }

        if (main.Parameters.Count != 0 || main.ReturnsValue)
        {
            throw new SemanticException($"точка входа должна иметь вид func {EntryPoint.Name}()", main.NamePosition);
        }
    }
}