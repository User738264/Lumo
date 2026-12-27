using Lumo.Semantics.UnitTests.Helpers;

using Xunit;

namespace Lumo.Semantics.UnitTests;

public class SemanticErrorOrderTests
{
    public static TheoryData<string, string> ProgramsWithSeveralViolations()
    {
        return new TheoryData<string, string>
        {
            // Нарушение типов стоит раньше неизвестной переменной, хотя проход переменных работает раньше.
            {
                "func main() { var a: int = 1.5; print_int(zz); }",
                "Строка 1, столбец 28: ожидается значение типа int, получено значение типа float"
            },

            // Неизвестная функция стоит раньше нарушения типов.
            {
                "func main() { unknown(); var a: int = true; }",
                "Строка 1, столбец 15: неизвестная функция 'unknown'"
            },

            // Нарушение правила Ф8 из последнего прохода стоит раньше break вне цикла из предыдущего прохода.
            {
                "func f() -> int { } func main() { break; }",
                "Строка 1, столбец 6: в функции 'f' не на всех путях есть возврат значения"
            },

            // Нарушение в теле стоит раньше повторного объявления функции.
            {
                "func main() { var a: int = true; } func main() {}",
                "Строка 1, столбец 28: ожидается значение типа int, получено значение типа bool"
            },

            // Нарушения на разных строках сравниваются по номеру строки, а не по номеру столбца.
            {
                "func main() {\n  print_int(1);\n  var b: int = true;\n}\nfunc f() { zz; }",
                "Строка 3, столбец 16: ожидается значение типа int, получено значение типа bool"
            },
        };
    }

    public static TheoryData<string, string> ProgramsWhereOneViolationCouldCauseAnother()
    {
        return new TheoryData<string, string>
        {
            // Оператор стоит левее вызова, но тип неизвестной функции не должен порождать ошибку у оператора.
            {
                "func main() { print_int(1 + unknown_fn()); }",
                "Строка 1, столбец 29: неизвестная функция 'unknown_fn'"
            },

            // Вызов с неверным числом аргументов не имеет типа и не порождает ошибку у оператора слева от него.
            {
                "func f(a: int) -> int { return a; } func main() { print_int(1 + f()); }",
                "Строка 1, столбец 65: функция f ожидает аргументов: 1"
            },
            {
                "type A = int[];\ntype A = float[];\nfunc main() {}",
                "Строка 2, столбец 6: повторное объявление типа 'A'"
            },
            {
                "func missing(x: Rows) {} func main() {}",
                "Строка 1, столбец 17: неизвестный тип 'Rows'"
            },
            {
                "func missing() -> Rows {} func main() {}",
                "Строка 1, столбец 19: неизвестный тип 'Rows'"
            },
            {
                "func main() { 1 + copy(123); }",
                "Строка 1, столбец 24: ожидается массив, получено значение типа int"
            },
            {
                "type Flags = bool[]; func main() { if (false) { new Flags{missing}; } }",
                "Строка 1, столбец 59: неизвестная переменная 'missing'"
            },
            {
                "type A = int[]; func main() { var a: A = new A{}; a[0][1] = 2; }",
                "Строка 1, столбец 55: ожидается массив, получено значение типа int"
            },

            // Присваивание неизвестной переменной не проверяет тип значения.
            {
                "func main() { var a: int = 0; b = true; }",
                "Строка 1, столбец 31: неизвестная переменная 'b'"
            },
        };
    }

    [Theory]
    [MemberData(nameof(ProgramsWithSeveralViolations))]
    public void Reports_violation_that_stands_first_in_program_text(string source, string expectedMessage)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
    }

    [Theory]
    [MemberData(nameof(ProgramsWhereOneViolationCouldCauseAnother))]
    public void Reports_root_cause_without_follow_up_violations(string source, string expectedMessage)
    {
        SemanticException error = SemanticRunner.Error(source);

        Assert.Equal(expectedMessage, error.Message);
    }
}