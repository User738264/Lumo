using Lumo.Ast;
using Lumo.Execution;
using Lumo.Parsing;
using Lumo.Semantics;

namespace Lumo.Cli;

/// <summary>
/// Конвейер интерпретатора: парсер строит AST, анализатор проверяет его, затем вычислитель выполняет.
/// Выполнение начинается только после успешного разбора, поэтому ошибки компиляции
/// обнаруживаются до первого ввода и вывода. Разбор и проверка выполняются в потоке с большим стеком,
/// потому что рекурсивно обходят глубокие деревья.
/// </summary>
public static class Interpreter
{
    public static void Run(string source, IEnvironment environment)
    {
        ProgramNode program = LargeStackRunner.Run(() =>
        {
            Parser parser = new(source);
            ProgramNode parsed = parser.ParseProgram();
            SemanticAnalyzer.Analyze(parsed);
            return parsed;
        });

        AstEvaluator evaluator = new(environment);
        evaluator.Execute(program);
    }
}