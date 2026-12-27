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
            { "func main() { 1 + ; }", "Строка 1, столбец 19: ожидается выражение", 19 },
            { "func main() { print_int(1, ); }", "Строка 1, столбец 28: ожидается выражение", 28 },
            { "func main() { print_int((1 + 2); }", "Строка 1, столбец 32: ожидается ')', получено ';'", 32 },

            // Токен, с которого не может начинаться выражение.
            { "func main() { ; }", "Строка 1, столбец 15: ожидается выражение", 15 },
            { "func main() { +2; }", "Строка 1, столбец 15: ожидается выражение", 15 },
        };
    }

    public static TheoryData<string, string, int> FunctionAndStatementErrors()
    {
        return new TheoryData<string, string, int>
        {
            // Присваивание не выражение: цепочка a = b = 1 недопустима.
            { "func main() { a = b = 1; }", "Строка 1, столбец 21: ожидается ';', получено '='", 21 },
            { "type Rows = int[][]; func main() {}", "Строка 1, столбец 18: ожидается ';', получено '['", 18 },
            { "type Rows = int[3]; func main() {}", "Строка 1, столбец 17: ожидается ']', получено '3'", 17 },
            { "func main() { new Words{1,}; }", "Строка 1, столбец 27: ожидается выражение", 27 },
            { "func main() { new Names[4; }", "Строка 1, столбец 26: ожидается ']', получено ';'", 26 },
            { "func main() { name[]; }", "Строка 1, столбец 20: ожидается выражение", 20 },

            // Запятая в конце списка параметров.
            { "func f(a: int,) {}", "Строка 1, столбец 15: ожидается идентификатор, получено ')'", 15 },

            // Стрелка без типа результата.
            { "func f() -> {}", "Строка 1, столбец 13: ожидается тип, получено '{'", 13 },

            // Нет точки с запятой после return.
            { "func main() { return 1 }", "Строка 1, столбец 24: ожидается ';', получено '}'", 24 },
        };
    }

    public static TheoryData<string, string, int> BranchingAndLoopErrors()
    {
        return new TheoryData<string, string, int>
        {
            // Сравнение неассоциативно: вторая операция в цепочке не принимается.
            { "func main() { 1 < 2 < 3; }", "Строка 1, столбец 21: сравнения нельзя объединять в цепочку: используйте скобки или '&&'", 21 },
            { "func main() { 1 == 2 == 3; }", "Строка 1, столбец 22: сравнения нельзя объединять в цепочку: используйте скобки или '&&'", 22 },

            // Условие обязано быть в круглых скобках, а тело и ветка else — блоком.
            { "func main() { if 1 < 2 { } }", "Строка 1, столбец 18: ожидается '(', получено '1'", 18 },
            { "func main() { if (1 < 2) print_int(1); }", "Строка 1, столбец 26: ожидается '{', получено 'print_int'", 26 },
            { "func main() { if (1 < 2) { } else print_int(1); }", "Строка 1, столбец 35: ожидается '{', получено 'print_int'", 35 },
            { "func main() { while (1 < 2 { } }", "Строка 1, столбец 28: ожидается ')', получено '{'", 28 },

            // Заголовок for состоит из трёх частей, разделённых точками с запятой.
            { "func main() { for (var i: int = 0; i < 3) { } }", "Строка 1, столбец 41: ожидается ';', получено ')'", 41 },
            { "func main() { for (var i: int = 0; i < 3; i = i + 1;) { } }", "Строка 1, столбец 52: ожидается ')', получено ';'", 52 },
            { "func main() { for (;; var i: int = 0) { } }", "Строка 1, столбец 23: ожидается выражение", 23 },
            { "func main() { for (1 + 2 = 3;;) { } }", "Строка 1, столбец 26: слева от '=' ожидается имя переменной или элемент массива", 26 },

            // После break и continue нужна точка с запятой; else без if — ошибка.
            { "func main() { break }", "Строка 1, столбец 21: ожидается ';', получено '}'", 21 },
            { "func main() { continue }", "Строка 1, столбец 24: ожидается ';', получено '}'", 24 },
            { "func main() { else { } }", "Строка 1, столбец 15: ожидается выражение", 15 },
        };
    }

    [Theory]
    [MemberData(nameof(StructureErrors))]
    public void Rejects_broken_program_structure(string source, string expectedMessage, int expectedColumn)
    {
        SyntaxErrorException error = ParserRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(SyntaxErrors))]
    public void Rejects_syntax_error_in_statement(string source, string expectedMessage, int expectedColumn)
    {
        SyntaxErrorException error = ParserRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(FunctionAndStatementErrors))]
    public void Rejects_broken_function_declaration_and_statement(string source, string expectedMessage, int expectedColumn)
    {
        SyntaxErrorException error = ParserRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(BranchingAndLoopErrors))]
    public void Rejects_broken_branching_loop_and_comparison(string source, string expectedMessage, int expectedColumn)
    {
        SyntaxErrorException error = ParserRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Fact]
    public void Reports_line_and_column_of_error_on_later_line()
    {
        SyntaxErrorException error = ParserRunner.Error("func main() {\n  1 + ;\n}");

        Assert.Equal("Строка 2, столбец 7: ожидается выражение", error.Message);
        Assert.Equal(new SourcePosition(2, 7), error.Position);
    }
}