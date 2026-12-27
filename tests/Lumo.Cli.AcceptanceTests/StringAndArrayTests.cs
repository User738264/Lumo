using System.Diagnostics;
using System.Text;

using Lumo.Cli.AcceptanceTests.Helpers;

using Xunit;

namespace Lumo.Cli.AcceptanceTests;

public class StringAndArrayTests
{
    private const string Types = "type Numbers = int[]; type Names = string[]; type Flags = bool[]; type Weights = float[];\n";

    public static TheoryData<string, string, string> Expressions()
    {
        return new TheoryData<string, string, string>
        {
            { """print_string("\"" + "я\t🦊" + "\\");""", "", "\"я\t🦊\\" },
            { """print_int(len("")); print_int(len("é🦊")); print_string(substr("é🦊", 1, 2));""", "", "0\n3\ń🦊" },
            { """print_string(substr("ёж", 2, 0) + substr("", 0, 0) + "!");""", "", "!" },
            { """print_bool("я" == ("я" + "")); print_bool("A" != "a"); print_bool("é" == "é");""", "", "true\ntrue\nfalse\n" },
            { """print_string("[" + read_string() + "][" + read_string() + "]");""", " \tёж  \r\n\n", "[ \tёж  ][]" },
            { """print_string(to_string(parse_int("  -00012\t")));""", "", "-12" },
            { """print_string(to_string(parse_int("-9223372036854775808")));""", "", "-9223372036854775808" },
            { """print_string(to_string(parse_float("1.25e+2")));""", "", "125.0" },
            { """print_string(to_string(parse_float("-0.0")));""", "", "-0.0" },
            { "print_float(parse_float(to_string(1.25e-8)));", "", "1.25E-8\n" },
            { "var a: Flags = new Flags[read_int()]; a[len(a) - 1] = true; print_bool(a[0]); print_bool(a[2]);", "3", "false\ntrue\n" },
            { """var a: Names = new Names[1]; print_string("[" + a[0] + "]"); a[0] = "ёж"; print_string(copy(a)[0]);""", "", "[]ёж" },
            { "print_float(new Weights[1][0]); print_float(new Weights{1.25, 2.5}[1]);", "", "0.0\n2.5\n" },
            { "print_int(new Numbers[1][0]); print_int(len(copy(new Numbers{}))); print_int(len(new Flags[0]));", "", "0\n0\n0\n" },
            { "var a: Numbers = new Numbers{read_int(), read_int()}; a[read_int()] = read_int(); print_int(a[0]); print_int(a[1]);", "3\n4\n1\n8", "3\n8\n" },
        };
    }

    [Theory]
    [MemberData(nameof(Expressions))]
    public void Evaluates_strings_and_arrays(string body, string input, string output)
    {
        string source = Types + "func main() {" + body + "}";

        CliResult result = CliRunner.RunProgram(source, input);

        Assert.Equal(new CliResult(0, output, ""), result);
    }

    [Fact]
    public void Array_parameters_share_elements_and_copy_has_its_own_elements()
    {
        const string source = Types + """
            type OtherNumbers = int[];
            func change(values: OtherNumbers) {
                values[0] = 8;
                values = new OtherNumbers{99};
            }
            func main() {
                var a: Numbers = new Numbers{5};
                var b: OtherNumbers = a;
                var c: Numbers = copy(b);
                change(b);
                print_int(a[0]);
                print_int(b[0]);
                print_int(c[0]);
            }
            """;

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, "8\n8\n5\n", ""), result);
    }

    [Fact]
    public void Reassigning_a_string_parameter_preserves_the_original()
    {
        const string source = """
            func prefix(s: string) -> string {
                s = "до " + s;
                return s;
            }
            func main() {
                var word: string = "дома";
                print_string(prefix(word) + "\n" + word);
            }
            """;

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, "до дома\nдома", ""), result);
    }

    [Fact]
    public void Evaluates_array_then_index_then_assigned_value_once()
    {
        const string source = Types + """
            func scores(a: Numbers) -> Numbers { print_string("a"); return a; }
            func mark(label: string, n: int) -> int { print_string(label); return n; }
            func main() {
                var a: Numbers = new Numbers{0};
                scores(a)[mark("i", 0)] = mark("v", 7);
                print_int(a[0]);
            }
            """;

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, "aiv7\n", ""), result);
    }

    // Интерпретатор запускается отдельным процессом с кучей в 256 МБ, чтобы тесту не требовались гигабайты памяти.
    [Fact]
    public async Task Reports_runtime_error_when_string_does_not_fit_in_memory()
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "func main() { var s: string = \"a\"; while (true) { s = s + s; } }");
            ProcessStartInfo start = new("dotnet", [Path.Combine(AppContext.BaseDirectory, "lumo.dll"), path])
            {
                RedirectStandardError = true,
                StandardErrorEncoding = Encoding.UTF8,
            };
            start.Environment["DOTNET_GCHeapHardLimit"] = "0x10000000";
            using CancellationTokenSource timeout = new(TimeSpan.FromMinutes(1));
            using Process process = Process.Start(start)!;
            try
            {
                string error = await process.StandardError.ReadToEndAsync(timeout.Token);
                await process.WaitForExitAsync(timeout.Token);

                Assert.Equal(1, process.ExitCode);
                Assert.Contains("недостаточно памяти для строки", error);
            }
            finally
            {
                // При превышении времени ожидания процесс ещё работает и держит файл программы.
                if (!process.HasExited)
                {
                    process.Kill();
                    process.WaitForExit();
                }
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    public static TheoryData<string, string> InvalidExpressions()
    {
        return new TheoryData<string, string>
        {
            { "len(0);", "ожидается строка или массив" },
            { """copy("строка");""", "ожидается массив" },
            { "to_string(false);", "ожидается числовое значение" },
            { "parse_int(17);", "ожидается значение типа string" },
            { """substr("a", 0);""", "функция substr ожидает аргументов: 3" },
            { """substr("a", false, 1);""", "ожидается значение типа int" },
            { """print_string("a" + 2);""", "ожидается значение типа string" },
            { """print_bool("a" < "z");""", "ожидается числовое значение" },
            { "var a: Flags = new Numbers{1};", "ожидается значение типа bool[]" },
            { "new Numbers{1, true};", "ожидается значение типа int" },
            { "new Flags[2.0];", "ожидается значение типа int" },
            { "new Numbers{1}[false];", "ожидается значение типа int" },
            { "new Names[1][0] = 7;", "ожидается значение типа string" },
            { "print_bool(new Flags{} == new Flags{});", "массивы нельзя сравнивать" },
            { "print_bool(new Numbers{1} != new Numbers{1});", "массивы нельзя сравнивать" },
            { "new Flags[1][0][0];", "ожидается массив" },
            { "new Absent{};", "неизвестный тип 'Absent'" },
            { "var a: Absent = new Numbers{};", "неизвестный тип 'Absent'" },
        };
    }

    [Theory]
    [MemberData(nameof(InvalidExpressions))]
    public void Checks_types_even_in_an_uncalled_function(string body, string message)
    {
        string source = Types + "func main() { print_int(1); }\nfunc unused() {" + body + "}";

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(1, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains(message, result.Error);
    }

    public static TheoryData<string, string> RuntimeErrors()
    {
        return new TheoryData<string, string>
        {
            { """substr("ёж", -1, 0);""", "границы подстроки вне строки" },
            { """substr("ёж", 0, -1);""", "границы подстроки вне строки" },
            { """substr("🦊", 1, 1);""", "границы подстроки вне строки" },
            { """substr("я", 1, 9223372036854775807);""", "границы подстроки вне строки" },
            { """parse_int("12.0");""", "ожидается десятичная запись целого числа" },
            { """parse_int("9223372036854775808");""", "ожидается целое число в диапазоне int" },
            { """parse_float("NaN");""", "ожидается конечное число типа float" },
            { """parse_float("1,2");""", "ожидается конечное число типа float" },
            { "read_string();", "поток ввода исчерпан" },
            { "new Flags[-1];", "недопустимая длина массива" },
            { "new Numbers[9223372036854775807];", "недопустимая длина массива" },
            { "new Numbers{2}[-1];", "индекс за границами массива" },
            { "new Numbers{2}[9223372036854775807];", "индекс за границами массива" },
            { "new Numbers{}[0] = read_int();", "индекс за границами массива" },
        };
    }

    [Theory]
    [MemberData(nameof(RuntimeErrors))]
    public void Reports_runtime_errors_after_previous_output(string body, string message)
    {
        string source = Types + "func main() { print_int(1);\n" + body + "}";

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(1, result.ExitCode);
        Assert.Equal("1\n", result.Output);
        Assert.Contains(message, result.Error);
    }
}