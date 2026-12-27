using Lumo.Cli.AcceptanceTests.Helpers;

using Xunit;

namespace Lumo.Cli.AcceptanceTests;

/// <summary>
///  Приёмочные тесты семантических правил: программа синтаксически верна, но нарушает правило языка.
///  Для каждого правила из раздела «Правила семантики» спецификации есть хотя бы один случай.
///  Перед нарушением в каждой программе есть корректный вывод, который не должен появиться,
///  поскольку ошибки обнаруживаются до начала выполнения.
/// </summary>
public class SemanticErrorTests
{
    public static TheoryData<string, string> Violations()
    {
        return new TheoryData<string, string>
        {
            // Т1: повторное объявление типа массива.
            { "type A = int[];\ntype A = bool[];\n\nfunc main() {\n    print_int(1);\n}", "Строка 2, столбец 6: повторное объявление типа 'A'" },

            // Т2: тип не объявлен.
            { "func main() {\n    print_int(1);\n    var a: Absent = new Absent{};\n}", "Строка 3, столбец 12: неизвестный тип 'Absent'" },

            // В3: длина нового массива имеет тип int.
            { "type A = int[];\nfunc main() {\n    print_int(1);\n    var a: A = new A[2.0];\n}", "Строка 4, столбец 22: ожидается значение типа int, получено значение типа float" },

            // В4: типы аргументов len, copy и to_string.
            { "func main() {\n    print_int(1);\n    print_int(len(5));\n}", "Строка 3, столбец 19: ожидается строка или массив, получено значение типа int" },
            { "func main() {\n    print_int(1);\n    copy(\"a\");\n}", "Строка 3, столбец 10: ожидается массив, получено значение типа string" },
            { "func main() {\n    print_int(1);\n    print_string(to_string(true));\n}", "Строка 3, столбец 28: ожидается числовое значение, получено значение типа bool" },

            // Ф1: повторное объявление функции.
            { "func main() {\n    print_int(1);\n}\n\nfunc helper() {}\nfunc helper() {}", "Строка 6, столбец 6: повторное объявление функции 'helper'" },

            // Ф2: переопределение встроенной функции.
            { "func main() {\n    print_int(1);\n}\n\nfunc abs(x: int) -> int {\n    return x;\n}", "Строка 5, столбец 6: нельзя изменить объявление встроенной функции 'abs'" },

            // Нарушение Ф1 или Ф2 не порождает нарушений в вызовах, даже если вызов стоит раньше объявления.
            { "func main() {\n    print_float(abs(-1.5));\n}\n\nfunc abs(x: float) -> float {\n    return x;\n}", "Строка 5, столбец 6: нельзя изменить объявление встроенной функции 'abs'" },
            { "func main() {\n    f(1.5);\n}\n\nfunc f(a: int) {}\nfunc f(a: float) {}", "Строка 6, столбец 6: повторное объявление функции 'f'" },
            { "func main() {\n    f(1, 2);\n}\n\nfunc f(a: int) {}\nfunc f(a: int, b: int) {}", "Строка 6, столбец 6: повторное объявление функции 'f'" },

            // Ф3: нет точки входа либо она имеет неверный вид.
            { "func start() {\n    print_int(1);\n}", "Строка 1, столбец 6: ожидается функция main" },
            { "func main() -> int {\n    print_int(1);\n    return 0;\n}", "Строка 1, столбец 6: точка входа должна иметь вид func main()" },

            // Ф4: явный вызов main.
            { "func helper() {\n    main();\n}\n\nfunc main() {\n    print_int(1);\n}", "Строка 2, столбец 5: точку входа main нельзя вызывать явно" },

            // Ф5: вызов неизвестной функции.
            { "func main() {\n    print_int(1);\n    square(3);\n}", "Строка 3, столбец 5: неизвестная функция 'square'" },

            // Ф6: неверное число аргументов у пользовательской и встроенной функций.
            { "func sum(a: int, b: int) -> int {\n    return a + b;\n}\n\nfunc main() {\n    print_int(1);\n    print_int(sum(1));\n}", "Строка 7, столбец 15: функция sum ожидает аргументов: 2" },
            { "func main() {\n    print_int(1);\n    print_int(max());\n}", "Строка 3, столбец 15: функция max ожидает хотя бы один аргумент" },

            // Ф7: return не соответствует результату функции.
            { "func log(x: int) {\n    print_int(x);\n    return x;\n}\n\nfunc main() {\n    log(1);\n}", "Строка 3, столбец 5: функция log не возвращает значение" },
            { "func twice(x: int) -> int {\n    return;\n}\n\nfunc main() {\n    print_int(twice(1));\n}", "Строка 2, столбец 5: ожидается возвращаемое значение" },

            // Ф8: в функции с результатом нет return.
            { "func twice(x: int) -> int {\n    var result: int = x * 2;\n}\n\nfunc main() {\n    print_int(twice(1));\n}", "Строка 1, столбец 6: в функции 'twice' не на всех путях есть возврат значения" },

            // П1: имя не объявлено, объявлено позже, вышло из области видимости или принадлежит другой функции.
            { "func main() {\n    print_int(1);\n    print_int(total);\n}", "Строка 3, столбец 15: неизвестная переменная 'total'" },
            { "func main() {\n    print_int(1);\n    {\n        var inner: int = 5;\n    }\n    print_int(inner);\n}", "Строка 6, столбец 15: неизвестная переменная 'inner'" },
            { "func main() {\n    print_int(1);\n    count = 5;\n}", "Строка 3, столбец 5: неизвестная переменная 'count'" },

            // П2: повторное объявление в одной области, в том числе параметра.
            { "func main() {\n    print_int(1);\n    var size: int = 5;\n    var size: int = 6;\n}", "Строка 4, столбец 9: повторное объявление 'size' в этой области" },
            { "func area(width: int, height: int) -> int {\n    var width: int = height;\n    return width;\n}\n\nfunc main() {\n    print_int(area(1, 2));\n}", "Строка 2, столбец 9: повторное объявление 'width' в этой области" },

            // В1 и В3: процедура не даёт значения и не может быть операндом, аргументом, инициализатором, присваиваемым или возвращаемым.
            { "func main() {\n    print_int(1);\n    print_int(print_int(2) + 3);\n}", "Строка 3, столбец 28: print_int не возвращает значение" },
            { "func report(x: int) {\n    print_int(x);\n}\n\nfunc main() {\n    print_int(1);\n    var result: int = report(2);\n}", "Строка 7, столбец 23: report не возвращает значение" },
            { "func report(x: int) {\n    print_int(x);\n}\n\nfunc main() {\n    var result: int = 0;\n    print_int(1);\n    result = report(2);\n}", "Строка 8, столбец 14: report не возвращает значение" },
            { "func report(x: int) {\n    print_int(x);\n}\n\nfunc twice(x: int) -> int {\n    return report(x);\n}\n\nfunc main() {\n    print_int(twice(1));\n}", "Строка 6, столбец 12: report не возвращает значение" },

            // В3 и В1: булев результат нельзя присвоить переменной типа int или использовать в арифметике.
            { "func main() {\n    print_int(1);\n    var flag: int = 1 < 2;\n}", "Строка 3, столбец 23: ожидается значение типа int, получено значение типа bool" },
            { "func main() {\n    print_int(1);\n    print_int((1 < 2) + 1);\n}", "Строка 3, столбец 23: ожидается числовое значение, получено значение типа bool" },

            // В3: типы аргумента и возвращаемого значения проверяются по объявлению функции.
            { "func f(x: float, b: bool) {}\nfunc main() {\n    print_int(1);\n    f(1.0, 0);\n}", "Строка 4, столбец 12: ожидается значение типа bool, получено значение типа int" },
            { "func f() -> float {\n    return true;\n}\nfunc main() { print_int(1); }", "Строка 2, столбец 12: ожидается значение типа float, получено значение типа bool" },

            // В2: условие if, while и for имеет тип bool.
            { "func main() {\n    print_int(1);\n    while (1) {\n    }\n}", "Строка 3, столбец 12: ожидается значение типа bool, получено значение типа int" },
            { "func main() {\n    print_int(1);\n    for (var i: int = 0; i + 1; i = i + 1) {\n    }\n}", "Строка 3, столбец 28: ожидается значение типа bool, получено значение типа int" },

            // Ц1: break и continue вне цикла.
            { "func main() {\n    print_int(1);\n    break;\n}", "Строка 3, столбец 5: break допустим только внутри цикла" },
            { "func main() {\n    print_int(1);\n    if (true) {\n        continue;\n    }\n}", "Строка 4, столбец 9: continue допустим только внутри цикла" },

            // Ф8: возврат есть не на каждом пути выполнения.
            { "func sign(x: int) -> int {\n    if (x > 0) {\n        return 1;\n    }\n}\n\nfunc main() {\n    print_int(sign(1));\n}", "Строка 1, столбец 6: в функции 'sign' не на всех путях есть возврат значения" },

            // П1: переменная цикла for не видна после цикла.
            { "func main() {\n    print_int(1);\n    for (var i: int = 0; i < 2; i = i + 1) {\n    }\n    print_int(i);\n}", "Строка 5, столбец 15: неизвестная переменная 'i'" },
        };
    }

    [Theory]
    [MemberData(nameof(Violations))]
    public void Rejects_program_that_violates_semantic_rule(string source, string expectedError)
    {
        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(CliResult.Failure("", expectedError), result);
    }

    [Fact]
    public void Reports_semantic_error_before_reading_input_or_printing()
    {
        const string source = "func main() { print_int(read_int()); print_int(missing); }";

        CliResult result = CliRunner.RunProgram(source, "5\n");

        Assert.Equal(CliResult.Failure("", "Строка 1, столбец 48: неизвестная переменная 'missing'"), result);
    }

    [Fact]
    public void Reports_the_violation_that_comes_first_in_the_source_when_several_rules_are_broken()
    {
        const string source = """
            func main() {
                var a: int = 1.5;
                print_int(missing);
            }
            """;

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(CliResult.Failure("", "Строка 2, столбец 18: ожидается значение типа int, получено значение типа float"), result);
    }
}