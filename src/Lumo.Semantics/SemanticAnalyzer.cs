using Lumo.Ast;

namespace Lumo.Semantics;

/// <summary>
/// Фасад семантического анализа: запускает все проходы над деревом программы.
/// Остальные модули вызывают только его и не знают, из каких проходов состоит анализ.
/// </summary>
public static class SemanticAnalyzer
{
    /// <summary>
    /// Проверяет программу и записывает в её узлы вычисленные атрибуты.
    /// При нарушении правил языка выбрасывает SemanticException для нарушения, которое стоит в тексте раньше остальных.
    /// </summary>
    public static void Analyze(ProgramNode program)
    {
        SemanticErrors errors = new();
        FunctionTable functions = new();

        // Порядок важен: проходы читают атрибуты и таблицу, которые записали предыдущие.
        // Каждый проход после нарушения продолжает работу, поэтому выполняются все проходы.
        new ArrayTypePass(errors).Run(program);
        new FunctionTablePass(functions, errors).Run(program);
        new VariablePass(errors).Run(program);
        new CallPass(functions, errors).Run(program);
        new ExpressionTypePass(errors).Run(program);
        new LoopPass(errors).Run(program);
        new ReturnPass(errors).Run(program);

        errors.ThrowFirstIfAny();
    }
}