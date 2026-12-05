using Lumo.Semantics.UnitTests.Helpers;

using Xunit;

namespace Lumo.Semantics.UnitTests;

public class SemanticValidProgramTests
{
    public static TheoryData<string> ValidPrograms()
    {
        return new TheoryData<string>
        {
            // Сравнения в условиях, цикл с break и ветвление.
            "func main() { if (1 < 2) { } while (2 != 3) { break; } }",

            // Ф8: возврат на каждом пути — ветвление со всеми ветками else и возврат после цикла.
            "func sign(x: int) -> int { if (x < 0) { return -1; } else if (x == 0) { return 0; } else { return 1; } } func main() { print_int(sign(5)); }",
            "func f(x: int) -> int { while (x < 10) { x = x + 1; } return x; } func main() {}",

            // Ц1: break и continue внутри вложенных блоков и ветвлений цикла.
            "func f() -> int { for (var i: int = 0; i < 3; i = i + 1) { if (i == 1) { continue; } else { { break; } } } return 1; } func main() {}",

            // Все части заголовка for необязательны, а присваивание и вызов процедуры допустимы в инициализации и шаге.
            "func main() { for (;;) { break; } }",
            "func main() { var i: int = 0; for (i = 5; i < 6; i = i + 1) { } }",
            "func tick() {} func main() { for (tick(); false; tick()) { } }",

            // П1 и П2: переменная for живёт внутри цикла, а тело — вложенная область, где имя можно затенить.
            "func main() { for (var i: int = 0; i < 1; i = i + 1) { var i: int = 5; print_int(i); } }",
            "func main() { for (var i: int = 0; i < 1; i = i + 1) { } for (var i: int = 0; i < 1; i = i + 1) { } var i: int = 3; }",
            "func main() { var i: int = 0; for (var i: int = 1; i < 2; i = i + 1) { } }",

            // Выражение типа bool может быть самостоятельной инструкцией; результат отбрасывается.
            "func main() { true; 1 < 2; }",
        };
    }

    [Theory]
    [MemberData(nameof(ValidPrograms))]
    public void Accepts_valid_program(string source)
    {
        Exception? error = Record.Exception(() => SemanticRunner.Analyze(source));

        Assert.Null(error);
    }
}