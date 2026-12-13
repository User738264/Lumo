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

    public FunctionTablePass(FunctionTable functions, SemanticErrors errors)
        : base(errors)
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
            Errors.Report($"нельзя изменить объявление встроенной функции '{function.Name}'", function.NamePosition);
            _functions.MarkConflicting(function.Name);
            return;
        }

        if (!_functions.TryAdd(function))
        {
            Errors.Report($"повторное объявление функции '{function.Name}'", function.NamePosition);
            _functions.MarkConflicting(function.Name);
        }
    }

    private void CheckEntryPoint(ProgramNode program)
    {
        FunctionDeclaration? main = _functions.Find(EntryPoint.Name);
        if (main is null)
        {
            SourcePosition position = program.Functions.Count > 0 ? program.Functions[0].NamePosition : program.Position;
            Errors.Report($"ожидается функция {EntryPoint.Name}", position);
            return;
        }

        if (main.Parameters.Count != 0 || main.ReturnsValue)
        {
            Errors.Report($"точка входа должна иметь вид func {EntryPoint.Name}()", main.NamePosition);
        }
    }
}