using Lumo.Cli.AcceptanceTests.Helpers;

using Xunit;

namespace Lumo.Cli.AcceptanceTests;

public class ControlFlowTests
{
    public static TheoryData<string, string> Comparisons()
    {
        return new TheoryData<string, string>
        {
            { "3 == 3", "1\n" },
            { "3 == 4", "0\n" },
            { "3 != 4", "1\n" },
            { "3 != 3", "0\n" },
            { "3 < 4", "1\n" },
            { "4 < 4", "0\n" },
            { "4 <= 4", "1\n" },
            { "5 <= 4", "0\n" },
            { "5 > 4", "1\n" },
            { "4 > 4", "0\n" },
            { "4 >= 4", "1\n" },
            { "3 >= 4", "0\n" },

            // Сравнение связывает слабее арифметики и сравнивает значения выражений и вызовов.
            { "1 + 2 * 3 == 7", "1\n" },
            { "10 - 4 - 3 < 4 - 2", "0\n" },
            { "-3 < -2", "1\n" },
            { "max(1, 9) > min(5, 6)", "1\n" },
            { "-9223372036854775807 - 1 < 9223372036854775807", "1\n" },

            // Булевы литералы.
            { "true", "1\n" },
            { "false", "0\n" },
        };
    }

    public static TheoryData<string, string, string> ValidBodies()
    {
        return new TheoryData<string, string, string>
        {
            // Ветка else выполняется только при ложном условии; без else инструкция просто пропускается.
            { "if (1 > 2) { print_int(1); } else { print_int(2); } if (false) { print_int(3); } print_int(4);", "", "2\n4\n" },

            // Условие вычисляется заново перед каждой итерацией; ввод читается прямо в условии.
            { "var count: int = 0; while (read_int() > 0) { count = count + 1; } print_int(count);", "5\n3\n0\n9\n", "2\n" },

            // Тело цикла while может не выполниться ни разу.
            { "while (1 > 2) { print_int(1); } print_int(2);", "", "2\n" },

            // for: инициализация один раз, условие перед каждой итерацией, шаг после каждой.
            { "for (var i: int = 3; i > 0; i = i - 1) { print_int(i); }", "", "3\n2\n1\n" },

            // for с присваиванием в инициализации сохраняет значение переменной после цикла.
            { "var i: int = 0; for (i = 1; i < 4; i = i + 1) { } print_int(i);", "", "4\n" },

            // for с вызовом процедуры в шаге и пустым условием, которое прерывается через break.
            { "var n: int = 0; for (;; print_int(n)) { n = n + 1; if (n == 3) { break; } }", "", "1\n2\n" },

            // Переменная for видна только в цикле и затеняет внешнюю; после цикла внешняя снова видна.
            { "var i: int = 7; for (var i: int = 0; i < 2; i = i + 1) { print_int(i); } print_int(i);", "", "0\n1\n7\n" },

            // Переменная в теле цикла объявляется заново на каждой итерации.
            { "for (var i: int = 0; i < 3; i = i + 1) { var square: int = i * i; print_int(square); }", "", "0\n1\n4\n" },

            // continue в for выполняет шаг, поэтому цикл не зацикливается.
            { "for (var i: int = 0; i < 5; i = i + 1) { if (i == 1) { continue; } if (i == 3) { continue; } print_int(i); }", "", "0\n2\n4\n" },

            // break выходит только из ближайшего цикла.
            { "for (var i: int = 0; i < 3; i = i + 1) { for (var j: int = 0; j < 3; j = j + 1) { if (j == 1) { break; } print_int(i * 10 + j); } }", "", "0\n10\n20\n" },

            // break и continue внутри вложенных блоков и ветвлений цикла.
            { "var i: int = 0; while (true) { i = i + 1; { if (i < 3) { continue; } else { { break; } } } } print_int(i);", "", "3\n" },

            // else if выбирает первую подходящую ветку.
            { "var n: int = read_int(); if (n < 0) { print_int(1); } else if (n < 10) { print_int(2); } else if (n < 100) { print_int(3); } else { print_int(4); }", "50\n", "3\n" },
        };
    }

    [Theory]
    [MemberData(nameof(Comparisons))]
    public void Evaluates_comparison_in_condition(string condition, string expectedOutput)
    {
        string source = "func main() { if (" + condition + ") { print_int(1); } else { print_int(0); } }";

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, expectedOutput, ""), result);
    }

    [Theory]
    [MemberData(nameof(ValidBodies))]
    public void Runs_branching_and_loops(string body, string input, string expectedOutput)
    {
        string source = "func main() { " + body + " }";

        CliResult result = CliRunner.RunProgram(source, input);

        Assert.Equal(new CliResult(0, expectedOutput, ""), result);
    }

    [Fact]
    public void Computes_integer_square_root_of_the_largest_int()
    {
        TestProgram program = TestProgram.Load("integer_sqrt");

        CliResult result = CliRunner.RunCommand([program.SourcePath], "9223372036854775807\n2\n4\n");

        Assert.Equal(new CliResult(0, "3037000499\n1\n2\n", ""), result);
    }

    [Fact]
    public void Return_inside_loop_exits_the_function_immediately()
    {
        const string source = """
            func first_divisor(n: int) -> int {
                for (var d: int = 2; d < n; d = d + 1) {
                    if (n % d == 0) { return d; }
                }
                return n;
            }
            func main() { print_int(first_divisor(91)); print_int(first_divisor(13)); }
            """;

        Assert.Equal(new CliResult(0, "7\n13\n", ""), CliRunner.RunProgram(source, ""));
    }

    [Fact]
    public void Break_in_called_function_does_not_stop_the_callers_loop()
    {
        const string source = """
            func once() { while (true) { break; } print_int(1); }
            func main() { for (var i: int = 0; i < 3; i = i + 1) { once(); } }
            """;

        Assert.Equal(new CliResult(0, "1\n1\n1\n", ""), CliRunner.RunProgram(source, ""));
    }

    [Fact]
    public void Mutually_recursive_functions_may_be_declared_in_any_order()
    {
        const string source = """
            func main() { print_int(is_even(10)); print_int(is_even(7)); }
            func is_even(n: int) -> int { if (n == 0) { return 1; } return is_odd(n - 1); }
            func is_odd(n: int) -> int { if (n == 0) { return 0; } return is_even(n - 1); }
            """;

        Assert.Equal(new CliResult(0, "1\n0\n", ""), CliRunner.RunProgram(source, ""));
    }

    [Fact]
    public void Unbounded_direct_recursion_stops_with_a_language_error()
    {
        const string source = """
            func down(n: int) -> int { return down(n + 1); }
            func main() { print_int(1); print_int(down(0)); }
            """;
        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("1\n", result.Output);
        Assert.Contains("глубина вызовов", result.Error);
    }

    [Fact]
    public void Recursion_thousands_of_calls_deep_completes()
    {
        const string source = """
            func sum_to(n: int) -> int {
                if (n == 0) { return 0; }
                return n + sum_to(n - 1);
            }
            func main() { print_int(sum_to(5000)); }
            """;

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, "12502500\n", ""), result);
    }

    [Fact]
    public void Unbounded_recursion_inside_deeply_nested_statements_stops_with_a_language_error()
    {
        const string source = """
            func down(n: int) -> int {
                for (var i: int = 0; i < 1; i = i + 1) {
                    while (true) {
                        {
                            {
                                if (n >= 0 && (n % 2 == 0 || n % 2 == 1)) {
                                    return 1 + (2 * (3 + (4 * (5 + down(n + 1)))));
                                }
                            }
                        }
                    }
                }
                return 0;
            }
            func main() { print_int(down(0)); }
            """;

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(1, result.ExitCode);
        Assert.Contains("глубина вызовов", result.Error);
    }

    [Fact]
    public void Loop_that_never_ends_can_be_left_by_a_runtime_error_without_losing_output()
    {
        const string source = "func main() { var i: int = 1; while (true) { print_int(i); i = i * 1000000000; } }";
        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("1\n1000000000\n1000000000000000000\n", result.Output);
        Assert.Contains("целочисленное переполнение", result.Error);
    }
}