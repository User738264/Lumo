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
    /// При нарушении правил языка выбрасывает SemanticException.
    /// </summary>
    public static void Analyze(ProgramNode program)
    {
        FunctionTable functions = new();

        // Порядок важен: проходы читают атрибуты и таблицу, которые записали предыдущие.
        new FunctionTablePass(functions).Run(program);
        new VariablePass().Run(program);
        new CallPass(functions).Run(program);
        new ExpressionTypePass().Run(program);
        new LoopPass().Run(program);
        new ReturnPass().Run(program);
    }
}