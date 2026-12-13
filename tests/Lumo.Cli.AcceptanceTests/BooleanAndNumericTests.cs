using Lumo.Cli.AcceptanceTests.Helpers;

using Xunit;

namespace Lumo.Cli.AcceptanceTests;

public class BooleanAndNumericTests
{
    public static TheoryData<string, string, string> Expressions() => new()
    {
        { "print_bool(true || false && false); print_bool((true || false) && false);", "", "true\nfalse\n" },
        { "print_bool(!false && 2 + 3 < 6); print_bool(!!false);", "", "true\nfalse\n" },
        { "print_bool((1 < 2) == (3 < 4)); print_bool(true != true);", "", "true\nfalse\n" },
        { "var b: bool = false; while (!b) { b = true; } print_bool(b);", "", "true\n" },
        { "print_float(-1.5 + 2.0 * 4.0 - 0.25); print_float(7.0 / 2.0); print_int(7 / 2);", "", "6.25\n3.5\n3\n" },
        { "print_bool(0.25 <= 0.5); print_bool(-0.0 == 0.0); print_bool(1.5 != 2.5);", "", "true\ntrue\ntrue\n" },
        { "print_bool(3.0 > 2.0 && 2.0 >= 2.0 && -1.0 < 0.0);", "", "true\n" },
        { "print_int(to_int(-3.9)); print_int(to_int(3.9)); print_float(to_float(-7) / 2.0);", "", "-3\n3\n-3.5\n" },
        { "print_int(to_int(to_float(-9223372036854775807 - 1)));", "", "-9223372036854775808\n" },
        { "print_bool(9007199254740993 != 9007199254740992);", "", "true\n" },
        { "print_int(to_int(to_float(9007199254740993)));", "", "9007199254740992\n" },
        { "print_float(read_float() + read_float());", "+.5\n01.\n", "1.5\n" },
        { "print_float(read_float() + 1.25e1); print_float(2E-1);", " \t-3.5e+0\t\n", "9.0\n0.2\n" },
        { "print_float(2.0); print_float(-0.0); print_float(0.1 + 0.2);", "", "2.0\n-0.0\n0.30000000000000004\n" },
        { "print_float(1e20); print_float(1.5e-7); print_float(1e-5); print_float(0.0001);", "", "1.0E+20\n1.5E-7\n1.0E-5\n0.0001\n" },
        { "print_float(read_float()); print_float(read_float());", "1e-7\n123456.0\n", "1.0E-7\n123456.0\n" },

        // Границы записи без показателя: от 1e-4 включительно до 1e17 не включая.
        { "print_float(1e16); print_float(1e17); print_float(12345678901234568.0); print_float(123.0e15);", "", "10000000000000000.0\n1.0E+17\n12345678901234568.0\n1.23E+17\n" },
        { "print_float(0.0001); print_float(0.00009999); print_float(-0.00012345); print_float(-1.5e-7);", "", "0.0001\n9.999E-5\n-0.00012345\n-1.5E-7\n" },
    };

    public static TheoryData<string, string> InvalidBodies() => new()
    {
        { "var b: bool = 1;", "Строка 3, столбец 19: ожидается значение типа bool, получено значение типа int" },
        { "var b: bool = true; b = 0.5;", "Строка 3, столбец 29: ожидается значение типа bool, получено значение типа float" },
        { "print_bool(!1);", "Строка 3, столбец 16: ожидается значение типа bool, получено значение типа int" },
        { "print_bool(1 && false);", "Строка 3, столбец 18: ожидается значение типа bool, получено значение типа int" },
        { "print_bool(true || 1);", "Строка 3, столбец 21: ожидается значение типа bool, получено значение типа int" },
        { "print_bool(false && print_int(9));", "Строка 3, столбец 22: print_int не возвращает значение" },
        { "print_bool(true < false);", "Строка 3, столбец 21: ожидается числовое значение, получено значение типа bool" },
        { "print_bool(true == 1);", "Строка 3, столбец 21: ожидается значение типа bool, получено значение типа int" },
        { "print_float(true);", "Строка 3, столбец 17: ожидается значение типа float, получено значение типа bool" },
        { "print_bool(1.0);", "Строка 3, столбец 16: ожидается значение типа bool, получено значение типа float" },
        { "if (0.25) { }", "Строка 3, столбец 9: ожидается значение типа bool, получено значение типа float" },
        { "var n: float = 1;", "Строка 3, столбец 20: ожидается значение типа float, получено значение типа int" },
        { "var n: int = 1; n = 1.0;", "Строка 3, столбец 25: ожидается значение типа int, получено значение типа float" },
        { "print_float(1 + 2.0);", "Строка 3, столбец 19: ожидается значение типа int, получено значение типа float" },
        { "print_bool(1.0 == 1);", "Строка 3, столбец 20: ожидается значение типа float, получено значение типа int" },
        { "print_float(3.0 % 2.0);", "Строка 3, столбец 21: ожидается значение типа int, получено значение типа float" },
        { "print_int(3 % 2.0);", "Строка 3, столбец 17: ожидается значение типа int, получено значение типа float" },
        { "print_int(to_int(true));", "Строка 3, столбец 22: ожидается значение типа float, получено значение типа bool" },
        { "print_float(to_float(false));", "Строка 3, столбец 26: ожидается значение типа int, получено значение типа bool" },
        { "print_float(to_float(0.5));", "Строка 3, столбец 26: ожидается значение типа int, получено значение типа float" },
        { "print_int(to_int(1));", "Строка 3, столбец 22: ожидается значение типа float, получено значение типа int" },
        { "print_float(false + true);", "Строка 3, столбец 23: ожидается числовое значение, получено значение типа bool" },
        { "print_float(-true);", "Строка 3, столбец 17: ожидается числовое значение, получено значение типа bool" },
        { "print_float(to_float());", "Строка 3, столбец 17: функция to_float ожидает аргументов: 1" },
    };

    public static TheoryData<string, string> LeapYears() => new()
    {
        { "1900", "false\n" },
        { "2024", "true\n" },
        { "2023", "false\n" },
    };

    [Theory]
    [MemberData(nameof(Expressions))]
    public void Evaluates_typed_expressions(string body, string input, string output)
    {
        string source = "func main() { " + body + " }";

        CliResult result = CliRunner.RunProgram(source, input);

        Assert.Equal(new CliResult(0, output, ""), result);
    }

    [Theory]
    [MemberData(nameof(InvalidBodies))]
    public void Rejects_type_errors_before_any_input_or_output(string body, string expectedError)
    {
        string source = "func main() {\n    print_int(read_int());\n    " + body + "\n}";

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(CliResult.Failure("", expectedError), result);
    }

    [Theory]
    [MemberData(nameof(LeapYears))]
    public void Classifies_year_with_the_leap_year_program(string year, string expectedOutput)
    {
        TestProgram program = TestProgram.Load("leap_year");

        CliResult result = CliRunner.RunCommand([program.SourcePath], year);

        Assert.Equal(new CliResult(0, expectedOutput, ""), result);
    }

    [Fact]
    public void Evaluates_only_the_needed_operands_once_and_from_left_to_right()
    {
        const string source = """
            func probe(id: int, value: bool) -> bool { print_int(id); return value; }
            func main() {
                print_bool(probe(1, false) && probe(2, true));
                print_bool(probe(3, true) || probe(4, false));
                print_bool(probe(5, true) && probe(6, false));
                print_bool(probe(7, false) || probe(8, true));
                print_bool(false && read_int() == 0);
                print_bool(true || 1 / 0 == 0);
            }
            """;

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, "1\nfalse\n3\ntrue\n5\n6\nfalse\n7\n8\ntrue\nfalse\ntrue\n", ""), result);
    }

    [Fact]
    public void Preserves_typed_parameters_results_and_shadowed_variables()
    {
        const string source = """
            func choose(value: float, negate: bool) -> float {
                if (negate) { return -value; }
                return value;
            }
            func main() {
                var value: float = read_float();
                { var value: bool = false; print_bool(!value); }
                value = choose(value, true);
                print_float(value);
            }
            """;

        CliResult result = CliRunner.RunProgram(source, "2.25");

        Assert.Equal(new CliResult(0, "true\n-2.25\n", ""), result);
    }
}