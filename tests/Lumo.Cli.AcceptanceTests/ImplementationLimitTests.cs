using System.Globalization;

using Lumo.Cli.AcceptanceTests.Helpers;

using Xunit;

namespace Lumo.Cli.AcceptanceTests;

/// <summary>
///  Приёмочные тесты предельных размеров программы: глубокая вложенность и длинные выражения
///  принимаются до предела, а за пределом дают ошибку языка вместо аварийного завершения процесса.
/// </summary>
public class ImplementationLimitTests
{
    public static TheoryData<int> AcceptedDepths() => new() { 1_000, 9_000 };

    public static TheoryData<int> RejectedDepths() => new() { 20_000, 1_000_000 };

    public static TheoryData<int> AcceptedTermCounts() => new() { 1_000, 100_000 };

    public static TheoryData<int> RejectedTermCounts() => new() { 150_000 };

    public static TheoryData<string> RecursionsInsideDeepSyntax() => new()
    {
        "func f(n: int) -> int { return f(n + 1)" + string.Concat(Enumerable.Repeat(" + 1", 1_000)) + "; }",
        "func f(n: int) -> int { " + new string('{', 3_000) + " return f(n + 1); " + new string('}', 3_000) + " }",
    };

    [Theory]
    [MemberData(nameof(RecursionsInsideDeepSyntax))]
    public void Stops_recursion_inside_deep_syntax_with_a_language_error(string function)
    {
        string source = function + " func main() { print_int(f(0)); }";

        CliResult result = CliRunner.RunProgram(source, "");

        AssertRejected(result, "превышена глубина вызовов функций");
    }

    [Theory]
    [MemberData(nameof(AcceptedDepths))]
    public void Accepts_deeply_nested_parentheses(int depth)
    {
        string source = "func main() { print_int(" + new string('(', depth) + "1" + new string(')', depth) + "); }";

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, "1\n", ""), result);
    }

    [Theory]
    [MemberData(nameof(AcceptedDepths))]
    public void Accepts_deeply_nested_blocks(int depth)
    {
        string source = BlocksAroundPrint(depth);

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, "1\n", ""), result);
    }

    [Theory]
    [MemberData(nameof(AcceptedTermCounts))]
    public void Accepts_long_chain_of_operators(int termCount)
    {
        string source = SumOfOnes(termCount);

        CliResult result = CliRunner.RunProgram(source, "");

        Assert.Equal(new CliResult(0, termCount.ToString(CultureInfo.InvariantCulture) + "\n", ""), result);
    }

    [Theory]
    [MemberData(nameof(RejectedDepths))]
    public void Rejects_too_deeply_nested_parentheses(int depth)
    {
        string source = "func main() { print_int(" + new string('(', depth) + "1" + new string(')', depth) + "); }";

        CliResult result = CliRunner.RunProgram(source, "");

        AssertRejected(result, "превышена допустимая вложенность");
    }

    [Theory]
    [MemberData(nameof(RejectedDepths))]
    public void Rejects_too_deeply_nested_blocks(int depth)
    {
        string source = BlocksAroundPrint(depth);

        CliResult result = CliRunner.RunProgram(source, "");

        AssertRejected(result, "превышена допустимая вложенность");
    }

    [Theory]
    [MemberData(nameof(RejectedDepths))]
    public void Rejects_too_long_chain_of_unary_operators(int depth)
    {
        string source = "func main() { print_int(" + new string('-', depth) + "1); }";

        CliResult result = CliRunner.RunProgram(source, "");

        AssertRejected(result, "превышена допустимая вложенность");
    }

    [Theory]
    [MemberData(nameof(RejectedTermCounts))]
    public void Rejects_expression_with_too_many_operators(int termCount)
    {
        string source = SumOfOnes(termCount);

        CliResult result = CliRunner.RunProgram(source, "");

        AssertRejected(result, "в выражении слишком много операторов");
    }

    // Строит программу, которая печатает 1 внутри указанного числа вложенных блоков.
    private static string BlocksAroundPrint(int depth)
    {
        return "func main() { " + string.Concat(Enumerable.Repeat("{ ", depth)) + "print_int(1); "
            + string.Concat(Enumerable.Repeat("} ", depth)) + "}";
    }

    // Строит программу, которая печатает сумму указанного числа единиц, записанную одним выражением.
    private static string SumOfOnes(int termCount)
    {
        return "func main() { print_int(" + string.Join('+', Enumerable.Repeat("1", termCount)) + "); }";
    }

    private static void AssertRejected(CliResult result, string expectedMessage)
    {
        Assert.Equal(1, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains(expectedMessage, result.Error);
    }
}