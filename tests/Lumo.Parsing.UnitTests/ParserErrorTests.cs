using Lumo.Lexing;
using Lumo.Parsing.UnitTests.Helpers;

using Xunit;

namespace Lumo.Parsing.UnitTests;

public class ParserErrorTests
{
    public static TheoryData<string, string, int> StructureErrors()
    {
        return new TheoryData<string, string, int>
        {
            // Нарушена структура программы.
            { "", "Строка 1, столбец 1: ожидается 'func', получено конец файла", 1 },
            { "main() {}", "Строка 1, столбец 1: ожидается 'func', получено 'main'", 1 },
            { "func 5() {}", "Строка 1, столбец 6: ожидается идентификатор, получено '5'", 6 },
            { "func main(x) {}", "Строка 1, столбец 12: ожидается ':', получено ')'", 12 },
            { "func main()", "Строка 1, столбец 12: ожидается '{', получено конец файла", 12 },
            { "func main() {", "Строка 1, столбец 14: ожидается '}', получено конец файла", 14 },
        };
    }

    public static TheoryData<string, string, int> SyntaxErrors()
    {
        return new TheoryData<string, string, int>
        {
            // Нет точки с запятой, операнда или закрывающей скобки.
            { "func main() { print_int(1) }", "Строка 1, столбец 28: ожидается ';', получено '}'", 28 },
            { "func main() { 1 + ; }", "Строка 1, столбец 19: ожидается число, имя или выражение в скобках", 19 },
            { "func main() { print_int(1, ); }", "Строка 1, столбец 28: ожидается число, имя или выражение в скобках", 28 },
            { "func main() { print_int((1 + 2); }", "Строка 1, столбец 32: ожидается ')', получено ';'", 32 },

            // Токен, с которого не может начинаться выражение.
            { "func main() { ; }", "Строка 1, столбец 15: ожидается число, имя или выражение в скобках", 15 },
            { "func main() { +2; }", "Строка 1, столбец 15: ожидается число, имя или выражение в скобках", 15 },
        };
    }

    public static TheoryData<string, string, int> FunctionAndStatementErrors()
    {
        return new TheoryData<string, string, int>
        {
            // Присваивание не выражение: цепочка a = b = 1 недопустима.
            { "func main() { a = b = 1; }", "Строка 1, столбец 21: ожидается ';', получено '='", 21 },

            // Запятая в конце списка параметров.
            { "func f(a: int,) {}", "Строка 1, столбец 15: ожидается идентификатор, получено ')'", 15 },

            // Стрелка без типа результата.
            { "func f() -> {}", "Строка 1, столбец 13: ожидается 'int', получено '{'", 13 },

            // Нет точки с запятой после return.
            { "func main() { return 1 }", "Строка 1, столбец 24: ожидается ';', получено '}'", 24 },
        };
    }

    [Theory]
    [MemberData(nameof(StructureErrors))]
    public void Rejects_broken_program_structure(string source, string expectedMessage, int expectedColumn)
    {
        CompilationException error = ParserRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(SyntaxErrors))]
    public void Rejects_syntax_error_in_statement(string source, string expectedMessage, int expectedColumn)
    {
        CompilationException error = ParserRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(FunctionAndStatementErrors))]
    public void Rejects_broken_function_declaration_and_statement(string source, string expectedMessage, int expectedColumn)
    {
        CompilationException error = ParserRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Fact]
    public void Reports_line_and_column_of_error_on_later_line()
    {
        CompilationException error = ParserRunner.Error("func main() {\n  1 + ;\n}");

        Assert.Equal("Строка 2, столбец 7: ожидается число, имя или выражение в скобках", error.Message);
        Assert.Equal(new SourcePosition(2, 7), error.Position);
    }
}