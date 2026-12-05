using Lumo.Lexing;
using Lumo.Semantics.UnitTests.Helpers;

using Xunit;

namespace Lumo.Semantics.UnitTests;

public class SemanticErrorTests
{
    public static TheoryData<string, string, int> FunctionErrors()
    {
        return new TheoryData<string, string, int>
        {
            // Ф1: имена функций различны; ошибка указывает на имя второго объявления.
            { "func main() {} func main() {}", "Строка 1, столбец 21: повторное объявление функции 'main'", 21 },
            { "func main() {} func f() {} func f(x: int) {}", "Строка 1, столбец 33: повторное объявление функции 'f'", 33 },

            // Ф2: нельзя объявить функцию с именем встроенной.
            { "func main() {} func min() {}", "Строка 1, столбец 21: нельзя изменить объявление встроенной функции 'min'", 21 },
            { "func print_int(x: int) {} func main() {}", "Строка 1, столбец 6: нельзя изменить объявление встроенной функции 'print_int'", 6 },

            // Ф3: точка входа — функция main без параметров и результата.
            { "func other() {}", "Строка 1, столбец 6: ожидается функция main", 6 },
            { "func main(x: int) {}", "Строка 1, столбец 6: точка входа должна иметь вид func main()", 6 },
            { "func main() -> int { return 0; }", "Строка 1, столбец 6: точка входа должна иметь вид func main()", 6 },

            // Ф4: main нельзя вызывать, в том числе из самой себя.
            { "func main() { main(); }", "Строка 1, столбец 15: точку входа main нельзя вызывать явно", 15 },
            { "func f() { main(); } func main() {}", "Строка 1, столбец 12: точку входа main нельзя вызывать явно", 12 },

            // Ф5: вызываемая функция должна существовать; ошибка указывает на имя функции.
            { "func main() { unknown(); }", "Строка 1, столбец 15: неизвестная функция 'unknown'", 15 },
            { "func main() { print_int(unknown(1) + 2); }", "Строка 1, столбец 25: неизвестная функция 'unknown'", 25 },

            // Ф6: число аргументов равно числу параметров; у встроенных функций — числу из их описания.
            { "func f(a: int) {} func main() { f(); }", "Строка 1, столбец 33: функция f ожидает аргументов: 1", 33 },
            { "func f() {} func main() { f(1); }", "Строка 1, столбец 27: функция f ожидает аргументов: 0", 27 },
            { "func f(a: int, b: int) {} func main() { f(1, 2, 3); }", "Строка 1, столбец 41: функция f ожидает аргументов: 2", 41 },
            { "func main() { read_int(2); }", "Строка 1, столбец 15: функция read_int ожидает аргументов: 0", 15 },
            { "func main() { print_int(); }", "Строка 1, столбец 15: функция print_int ожидает аргументов: 1", 15 },
            { "func main() { print_int(2, 3); }", "Строка 1, столбец 15: функция print_int ожидает аргументов: 1", 15 },
            { "func main() { abs(1, 2); }", "Строка 1, столбец 15: функция abs ожидает аргументов: 1", 15 },
            { "func main() { min(); }", "Строка 1, столбец 15: функция min ожидает хотя бы один аргумент", 15 },
            { "func main() { max(); }", "Строка 1, столбец 15: функция max ожидает хотя бы один аргумент", 15 },
        };
    }

    public static TheoryData<string, string, int> ReturnErrors()
    {
        return new TheoryData<string, string, int>
        {
            // Ф7: return с выражением допустим только в функции с результатом, а return без выражения — только в процедуре.
            { "func f() { return 1; } func main() {}", "Строка 1, столбец 12: функция f не возвращает значение", 12 },
            { "func main() { { return 1; } }", "Строка 1, столбец 17: функция main не возвращает значение", 17 },
            { "func f() -> int { return; } func main() {}", "Строка 1, столбец 19: ожидается возвращаемое значение", 19 },

            // Ф8: в теле функции с результатом должен быть return; ошибка указывает на имя функции.
            { "func f() -> int {} func main() {}", "Строка 1, столбец 6: в функции 'f' не на всех путях есть возврат значения", 6 },
            { "func f(x: int) -> int { var y: int = x; { y = 1; } } func main() {}", "Строка 1, столбец 6: в функции 'f' не на всех путях есть возврат значения", 6 },

            // Ф8: возврат есть не на каждом пути: ветвление без else или с ветками, не все из которых возвращают значение.
            { "func f(x: int) -> int { if (x < 1) { return 1; } } func main() {}", "Строка 1, столбец 6: в функции 'f' не на всех путях есть возврат значения", 6 },
            { "func f(x: int) -> int { if (x < 1) { return 1; } else { x = 2; } } func main() {}", "Строка 1, столбец 6: в функции 'f' не на всех путях есть возврат значения", 6 },
            { "func f(x: int) -> int { if (x < 1) { return 1; } else if (x < 2) { return 2; } } func main() {}", "Строка 1, столбец 6: в функции 'f' не на всех путях есть возврат значения", 6 },

            // Ф8: возврат внутри цикла не считается, потому что тело цикла может не выполниться.
            { "func f(x: int) -> int { while (true) { return 1; } } func main() {}", "Строка 1, столбец 6: в функции 'f' не на всех путях есть возврат значения", 6 },
            { "func f(x: int) -> int { for (;;) { return 1; } } func main() {}", "Строка 1, столбец 6: в функции 'f' не на всех путях есть возврат значения", 6 },
        };
    }

    public static TheoryData<string, string, int> VariableErrors()
    {
        return new TheoryData<string, string, int>
        {
            // П1: имя должно быть объявлено выше и видно в этой области.
            { "func main() { x; }", "Строка 1, столбец 15: неизвестная переменная 'x'", 15 },
            { "func main() { x = 1; }", "Строка 1, столбец 15: неизвестная переменная 'x'", 15 },
            { "func main() { var x: int = x + 1; }", "Строка 1, столбец 28: неизвестная переменная 'x'", 28 },
            { "func main() { { var x: int = 1; } print_int(x); }", "Строка 1, столбец 45: неизвестная переменная 'x'", 45 },
            { "func main() { print_int(x); var x: int = 1; }", "Строка 1, столбец 25: неизвестная переменная 'x'", 25 },
            { "func f() {} func main() { f; }", "Строка 1, столбец 27: неизвестная переменная 'f'", 27 },
            { "func show() { print_int(x); } func main() { var x: int = 1; show(); }", "Строка 1, столбец 25: неизвестная переменная 'x'", 25 },

            // П1: переменная цикла for и переменная тела цикла видны только внутри него.
            { "func main() { for (var i: int = 0; i < 1; i = i + 1) { } print_int(i); }", "Строка 1, столбец 68: неизвестная переменная 'i'", 68 },
            { "func main() { for (var i: int = i; ;) { break; } }", "Строка 1, столбец 33: неизвестная переменная 'i'", 33 },
            { "func main() { while (false) { var k: int = 1; } print_int(k); }", "Строка 1, столбец 59: неизвестная переменная 'k'", 59 },

            // П2: имя объявляется в области не более одного раза; параметры и верх тела функции — одна область.
            { "func main() { var x: int = 1; var x: int = 2; }", "Строка 1, столбец 35: повторное объявление 'x' в этой области", 35 },
            { "func main() { { var y: int = 1; var y: int = 2; } }", "Строка 1, столбец 37: повторное объявление 'y' в этой области", 37 },
            { "func f(x: int) { var x: int = 2; } func main() {}", "Строка 1, столбец 22: повторное объявление 'x' в этой области", 22 },
            { "func f(x: int, x: int) {} func main() {}", "Строка 1, столбец 16: повторное объявление 'x' в этой области", 16 },
        };
    }

    public static TheoryData<string, string, int> ValueErrors()
    {
        return new TheoryData<string, string, int>
        {
            // В1: вызов процедуры не даёт значения; ошибка указывает на позицию того, кто значение требует.
            { "func main() { print_int(print_int(2)); }", "Строка 1, столбец 25: print_int не возвращает значение", 25 },
            { "func main() { print_int(2) + 3; }", "Строка 1, столбец 28: print_int не возвращает значение", 28 },
            { "func main() { 3 * print_int(2); }", "Строка 1, столбец 17: print_int не возвращает значение", 17 },
            { "func main() { -print_int(2); }", "Строка 1, столбец 15: print_int не возвращает значение", 15 },
            { "func main() { (print_int(1)) + 1; }", "Строка 1, столбец 30: print_int не возвращает значение", 30 },
            { "func f() {} func main() { var x: int = f(); }", "Строка 1, столбец 40: f не возвращает значение", 40 },
            { "func f() {} func main() { var x: int = 0; x = f(); }", "Строка 1, столбец 47: f не возвращает значение", 47 },
            { "func f() {} func g() -> int { return f(); } func main() {}", "Строка 1, столбец 38: f не возвращает значение", 38 },
            { "func f() {} func main() { max(1, f()); }", "Строка 1, столбец 34: f не возвращает значение", 34 },
        };
    }

    public static TheoryData<string, string, int> ConditionErrors()
    {
        return new TheoryData<string, string, int>
        {
            // В2: условие if, while и for имеет тип bool; ошибка указывает на условие.
            { "func main() { if (1) { } }", "Строка 1, столбец 19: ожидается значение типа bool, получено значение типа int", 19 },
            { "func main() { while (1 + 2) { } }", "Строка 1, столбец 24: ожидается значение типа bool, получено значение типа int", 24 },
            { "func main() { for (;1;) { } }", "Строка 1, столбец 21: ожидается значение типа bool, получено значение типа int", 21 },
            { "func main() { var x: int = 1; if (x) { } }", "Строка 1, столбец 35: ожидается значение типа bool, получено значение типа int", 35 },
            { "func main() { if (1 < 2) { } else if (3) { } }", "Строка 1, столбец 39: ожидается значение типа bool, получено значение типа int", 39 },

            // Вызов процедуры значения не имеет и условием быть не может.
            { "func f() {} func main() { if (f()) { } }", "Строка 1, столбец 31: f не возвращает значение", 31 },
            { "func f() {} func main() { while (f()) { } }", "Строка 1, столбец 34: f не возвращает значение", 34 },
        };
    }

    public static TheoryData<string, string, int> BoolValueErrors()
    {
        return new TheoryData<string, string, int>
        {
            // В1: результат сравнения и литералы true и false имеют тип bool и не могут быть числом.
            { "func main() { var x: int = 1 < 2; }", "Строка 1, столбец 30: ожидается значение типа int, получено значение типа bool", 30 },
            { "func main() { var x: int = 0; x = true; }", "Строка 1, столбец 35: ожидается значение типа int, получено значение типа bool", 35 },
            { "func main() { print_int(1 < 2); }", "Строка 1, столбец 27: ожидается значение типа int, получено значение типа bool", 27 },
            { "func f(a: int) {} func main() { f(true); }", "Строка 1, столбец 35: ожидается значение типа int, получено значение типа bool", 35 },
            { "func f() -> int { return 1 == 1; } func main() {}", "Строка 1, столбец 28: ожидается значение типа int, получено значение типа bool", 28 },
            { "func main() { for (var i: int = false; ;) { break; } }", "Строка 1, столбец 33: ожидается значение типа int, получено значение типа bool", 33 },

            // В1: операнды арифметики и сравнения — числа; ошибка указывает на знак операции.
            { "func main() { (1 < 2) + 1; }", "Строка 1, столбец 23: ожидается значение типа int, получено значение типа bool", 23 },
            { "func main() { -(1 < 2); }", "Строка 1, столбец 15: ожидается значение типа int, получено значение типа bool", 15 },
            { "func main() { 1 < (2 < 3); }", "Строка 1, столбец 17: ожидается значение типа int, получено значение типа bool", 17 },
            { "func main() { (1 < 2) == (3 < 4); }", "Строка 1, столбец 23: ожидается значение типа int, получено значение типа bool", 23 },
            { "func main() { if (true == false) { } }", "Строка 1, столбец 24: ожидается значение типа int, получено значение типа bool", 24 },

            // Вызов процедуры значения не имеет и операндом сравнения быть не может.
            { "func f() {} func main() { f() < 1; }", "Строка 1, столбец 31: f не возвращает значение", 31 },
        };
    }

    public static TheoryData<string, string, int> LoopErrors()
    {
        return new TheoryData<string, string, int>
        {
            // Ц1: break и continue допустимы только внутри цикла; ветвление и блок цикла не заменяют.
            { "func main() { break; }", "Строка 1, столбец 15: break допустим только внутри цикла", 15 },
            { "func main() { continue; }", "Строка 1, столбец 15: continue допустим только внутри цикла", 15 },
            { "func main() { if (true) { break; } }", "Строка 1, столбец 27: break допустим только внутри цикла", 27 },
            { "func main() { { continue; } }", "Строка 1, столбец 17: continue допустим только внутри цикла", 17 },

            // Ц1: после выхода из цикла и в другой функции цикла уже нет.
            { "func main() { while (true) { } break; }", "Строка 1, столбец 32: break допустим только внутри цикла", 32 },
            { "func main() { for (;;) { break; } continue; }", "Строка 1, столбец 35: continue допустим только внутри цикла", 35 },
            { "func main() { while (true) { } } func helper() { continue; }", "Строка 1, столбец 50: continue допустим только внутри цикла", 50 },
        };
    }

    [Theory]
    [MemberData(nameof(FunctionErrors))]
    public void Rejects_violation_of_function_rules(string source, string expectedMessage, int expectedColumn)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(ReturnErrors))]
    public void Rejects_violation_of_return_rules(string source, string expectedMessage, int expectedColumn)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(VariableErrors))]
    public void Rejects_violation_of_variable_rules(string source, string expectedMessage, int expectedColumn)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(ValueErrors))]
    public void Rejects_procedure_call_used_as_value(string source, string expectedMessage, int expectedColumn)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(ConditionErrors))]
    public void Rejects_condition_that_is_not_bool(string source, string expectedMessage, int expectedColumn)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(BoolValueErrors))]
    public void Rejects_value_of_wrong_type_where_int_is_required(string source, string expectedMessage, int expectedColumn)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Theory]
    [MemberData(nameof(LoopErrors))]
    public void Rejects_break_and_continue_outside_loop(string source, string expectedMessage, int expectedColumn)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
        Assert.Equal(new SourcePosition(1, expectedColumn), error.Position);
    }

    [Fact]
    public void Reports_line_and_column_of_error_on_later_line()
    {
        SemanticException error = SemanticRunner.Error("func main() {\n  print_int(x);\n}");

        Assert.Equal("Строка 2, столбец 13: неизвестная переменная 'x'", error.Message);
        Assert.Equal(new SourcePosition(2, 13), error.Position);
    }

    [Fact]
    public void Checks_bodies_of_functions_that_are_never_called()
    {
        SemanticException error = SemanticRunner.Error("func main() {} func unused() { missing; }");

        Assert.Equal("Строка 1, столбец 32: неизвестная переменная 'missing'", error.Message);
    }
}