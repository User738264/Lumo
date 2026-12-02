using Lumo.Ast;
using Lumo.Parsing;

using Xunit;

namespace Lumo.Semantics.UnitTests.Helpers;

/// <summary>
///  Вспомогательные методы для запуска семантического анализа в тестах.
/// </summary>
public static class SemanticRunner
{
    // Разбирает программу, не запуская семантический анализ: синтаксис в этих тестах всегда корректен.
    public static ProgramNode Parse(string source)
    {
        Parser parser = new(source);
        return parser.ParseProgram();
    }

    // Разбирает программу и выполняет полный семантический анализ.
    public static ProgramNode Analyze(string source)
    {
        ProgramNode program = Parse(source);
        SemanticAnalyzer.Analyze(program);
        return program;
    }

    // Разбирает программу и возвращает семантическую ошибку, которую находит анализ.
    public static SemanticException Error(string source)
    {
        ProgramNode program = Parse(source);
        return Assert.Throws<SemanticException>(() => SemanticAnalyzer.Analyze(program));
    }

    // Возвращает функцию по имени.
    public static FunctionDeclaration FindFunction(ProgramNode program, string name)
    {
        return program.Functions.Single(function => function.Name == name);
    }
}