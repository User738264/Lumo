using Lumo.Ast;
using Lumo.Execution.UnitTests.Helpers;

using Xunit;

using static Lumo.Execution.UnitTests.Helpers.AstFactory;

namespace Lumo.Execution.UnitTests;

public class AstEvaluatorControlFlowTests
{
    public static TheoryData<BinaryOperator, long, long, string> ComparisonCases()
    {
        return new TheoryData<BinaryOperator, long, long, string>
        {
            { BinaryOperator.Equal, 3, 3, "1\n" },
            { BinaryOperator.Equal, 3, 4, "0\n" },
            { BinaryOperator.NotEqual, 3, 4, "1\n" },
            { BinaryOperator.NotEqual, 3, 3, "0\n" },
            { BinaryOperator.Less, 3, 4, "1\n" },
            { BinaryOperator.Less, 4, 4, "0\n" },
            { BinaryOperator.Less, 5, 4, "0\n" },
            { BinaryOperator.LessEqual, 4, 4, "1\n" },
            { BinaryOperator.LessEqual, 5, 4, "0\n" },
            { BinaryOperator.Greater, 5, 4, "1\n" },
            { BinaryOperator.Greater, 4, 4, "0\n" },
            { BinaryOperator.GreaterEqual, 4, 4, "1\n" },
            { BinaryOperator.GreaterEqual, 3, 4, "0\n" },

            // Отрицательные числа и границы диапазона сравниваются без переполнения.
            { BinaryOperator.Less, -2, -1, "1\n" },
            { BinaryOperator.Less, long.MinValue, long.MaxValue, "1\n" },
            { BinaryOperator.GreaterEqual, long.MinValue, long.MaxValue, "0\n" },
        };
    }

    [Theory]
    [MemberData(nameof(ComparisonCases))]
    public void Compares_numbers_in_condition(BinaryOperator operation, long left, long right, string expectedOutput)
    {
        ProgramNode program = ProgramOf(
            If(
                Binary(operation, Literal(left), Literal(right)),
                Block(Exec(PrintInt(Literal(1)))),
                Block(Exec(PrintInt(Literal(0))))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal(expectedOutput, environment.Output);
    }

    public static TheoryData<bool, string> BoolLiteralCases()
    {
        return new TheoryData<bool, string>
        {
            { true, "1\n" },
            { false, "2\n" },
        };
    }

    public static TheoryData<long, string> ElseIfChainCases()
    {
        return new TheoryData<long, string>
        {
            // Метки веток: 100 — равно нулю, 200 — меньше десяти, 300 — остальные числа.
            { 0, "100\n" },
            { 5, "200\n" },
            { 50, "300\n" },
        };
    }

    [Theory]
    [MemberData(nameof(BoolLiteralCases))]
    public void Chooses_branch_by_bool_literal(bool condition, string expectedOutput)
    {
        ProgramNode program = ProgramOf(
            If(Bool(condition), Block(Exec(PrintInt(Literal(1)))), Block(Exec(PrintInt(Literal(2))))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal(expectedOutput, environment.Output);
    }

    [Fact]
    public void Skips_if_without_else_when_condition_is_false()
    {
        ProgramNode program = ProgramOf(
            If(Bool(false), Block(Exec(PrintInt(Literal(1))))),
            Exec(PrintInt(Literal(2))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("2\n", environment.Output);
    }

    [Theory]
    [MemberData(nameof(ElseIfChainCases))]
    public void Runs_only_the_first_matching_branch_of_else_if_chain(long value, string expectedOutput)
    {
        Statement chain = If(
            Binary(BinaryOperator.Equal, Variable("n"), Literal(0)),
            Block(Exec(PrintInt(Literal(100)))),
            If(
                Binary(BinaryOperator.Less, Variable("n"), Literal(10)),
                Block(Exec(PrintInt(Literal(200)))),
                Block(Exec(PrintInt(Literal(300))))));
        ProgramNode program = ProgramOf(Declare("n", Literal(value)), chain);
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal(expectedOutput, environment.Output);
    }

    [Fact]
    public void While_repeats_body_while_condition_holds()
    {
        // Цикл суммирует числа от 1 до 4 и после выхода печатает сумму.
        ProgramNode program = ProgramOf(
            Declare("i", Literal(1)),
            Declare("sum", Literal(0)),
            While(
                Binary(BinaryOperator.LessEqual, Variable("i"), Literal(4)),
                Block(
                    Assign("sum", Binary(BinaryOperator.Add, Variable("sum"), Variable("i"))),
                    Assign("i", Binary(BinaryOperator.Add, Variable("i"), Literal(1))))),
            Exec(PrintInt(Variable("sum"))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("10\n", environment.Output);
    }

    [Fact]
    public void While_does_not_run_body_when_condition_is_initially_false()
    {
        ProgramNode program = ProgramOf(
            While(Bool(false), Block(Exec(PrintInt(Literal(1))))),
            Exec(PrintInt(Literal(2))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("2\n", environment.Output);
    }

    [Fact]
    public void While_evaluates_condition_before_every_iteration()
    {
        // Условие читает ввод: цикл идёт, пока читается число больше нуля.
        ProgramNode program = ProgramOf(
            Declare("count", Literal(0)),
            While(
                Binary(BinaryOperator.Greater, ReadInt(), Literal(0)),
                Block(Assign("count", Binary(BinaryOperator.Add, Variable("count"), Literal(1))))),
            Exec(PrintInt(Variable("count"))));
        FakeEnvironment environment = new("5", "3", "0", "9");

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("2\n", environment.Output);
        Assert.Equal(1, environment.UnreadLineCount);
    }

    [Fact]
    public void For_runs_initializer_once_and_step_after_each_iteration()
    {
        // Цикл for печатает счётчик от 0 до 2: инициализация выполняется один раз, шаг — после каждой итерации.
        ProgramNode program = ProgramOf(
            For(
                Declare("i", Literal(0)),
                Binary(BinaryOperator.Less, Variable("i"), Literal(3)),
                Assign("i", Binary(BinaryOperator.Add, Variable("i"), Literal(1))),
                Block(Exec(PrintInt(Variable("i"))))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("0\n1\n2\n", environment.Output);
    }

    [Fact]
    public void For_variable_is_scoped_to_the_loop()
    {
        // Переменная цикла затеняет внешнюю i и исчезает после цикла: внешняя i снова видна, а имя j можно объявить заново.
        ProgramNode program = ProgramOf(
            Declare("i", Literal(7)),
            For(
                Declare("i", Literal(0)),
                Binary(BinaryOperator.Less, Variable("i"), Literal(2)),
                Assign("i", Binary(BinaryOperator.Add, Variable("i"), Literal(1))),
                Block()),
            Exec(PrintInt(Variable("i"))),
            For(
                Declare("j", Literal(5)),
                null,
                null,
                Block(Exec(PrintInt(Variable("j"))), Break())),
            Declare("j", Literal(1)),
            Exec(PrintInt(Variable("j"))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("7\n5\n1\n", environment.Output);
    }

    [Fact]
    public void For_without_header_parts_runs_until_break()
    {
        ProgramNode program = ProgramOf(
            For(null, null, null, Block(Exec(PrintInt(Literal(1))), Break())),
            Exec(PrintInt(Literal(2))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("1\n2\n", environment.Output);
    }

    [Fact]
    public void For_body_gets_fresh_scope_on_each_iteration()
    {
        // Переменная тела объявляется на каждой итерации заново; повторное объявление в той же области было бы ошибкой.
        ProgramNode program = ProgramOf(
            For(
                Declare("i", Literal(0)),
                Binary(BinaryOperator.Less, Variable("i"), Literal(2)),
                Assign("i", Binary(BinaryOperator.Add, Variable("i"), Literal(1))),
                Block(
                    Declare("copy", Binary(BinaryOperator.Multiply, Variable("i"), Literal(10))),
                    Exec(PrintInt(Variable("copy"))))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("0\n10\n", environment.Output);
    }

    [Fact]
    public void Break_leaves_while_and_skips_rest_of_body()
    {
        ProgramNode program = ProgramOf(
            While(Bool(true), Block(Exec(PrintInt(Literal(1))), Break(), Exec(PrintInt(Literal(2))))),
            Exec(PrintInt(Literal(3))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("1\n3\n", environment.Output);
    }

    [Fact]
    public void Break_inside_nested_block_and_branch_leaves_the_loop()
    {
        // Бесконечный цикл, в котором break стоит во вложенном блоке внутри ветвления; печать после блока не выполняется.
        ProgramNode program = ProgramOf(
            While(
                Bool(true),
                Block(
                    Block(If(Bool(true), Block(Break()))),
                    Exec(PrintInt(Literal(9))))),
            Exec(PrintInt(Literal(3))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("3\n", environment.Output);
    }

    [Fact]
    public void Continue_skips_rest_of_while_body()
    {
        // Цикл while печатает значения счётчика от 1 до 4, кроме 2: при i == 2 остаток тела пропускается.
        ProgramNode program = ProgramOf(
            Declare("i", Literal(0)),
            While(
                Binary(BinaryOperator.Less, Variable("i"), Literal(4)),
                Block(
                    Assign("i", Binary(BinaryOperator.Add, Variable("i"), Literal(1))),
                    If(Binary(BinaryOperator.Equal, Variable("i"), Literal(2)), Block(Continue())),
                    Exec(PrintInt(Variable("i"))))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("1\n3\n4\n", environment.Output);
    }

    [Fact]
    public void Continue_in_for_still_runs_the_step()
    {
        // Если бы continue пропускал шаг, цикл не завершился бы.
        ProgramNode program = ProgramOf(
            For(
                Declare("i", Literal(0)),
                Binary(BinaryOperator.Less, Variable("i"), Literal(5)),
                Assign("i", Binary(BinaryOperator.Add, Variable("i"), Literal(1))),
                Block(
                    If(Binary(BinaryOperator.Equal, Variable("i"), Literal(2)), Block(Continue())),
                    Exec(PrintInt(Variable("i"))))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("0\n1\n3\n4\n", environment.Output);
    }

    [Fact]
    public void Break_leaves_only_the_innermost_loop()
    {
        // Внешний цикл for выполняет два оборота; break во внутреннем while прерывает только его.
        ProgramNode program = ProgramOf(
            For(
                Declare("j", Literal(0)),
                Binary(BinaryOperator.Less, Variable("j"), Literal(2)),
                Assign("j", Binary(BinaryOperator.Add, Variable("j"), Literal(1))),
                Block(While(Bool(true), Block(Exec(PrintInt(Variable("j"))), Break())))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(program);

        Assert.Equal("0\n1\n", environment.Output);
    }

    [Fact]
    public void Break_in_called_function_does_not_affect_the_caller_loop()
    {
        FunctionDeclaration once = Function(
            "once",
            false,
            [],
            While(Bool(true), Block(Break())),
            Exec(PrintInt(Literal(1))));
        FunctionDeclaration main = Function(
            EntryPoint.Name,
            false,
            [],
            For(
                Declare("i", Literal(0)),
                Binary(BinaryOperator.Less, Variable("i"), Literal(2)),
                Assign("i", Binary(BinaryOperator.Add, Variable("i"), Literal(1))),
                Block(Exec(Call("once")))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(Program(main, once));

        Assert.Equal("1\n1\n", environment.Output);
    }

    [Fact]
    public void Return_inside_loop_exits_the_function_and_skips_later_statements()
    {
        FunctionDeclaration find = Function(
            "find",
            true,
            [],
            For(
                Declare("i", Literal(0)),
                null,
                Assign("i", Binary(BinaryOperator.Add, Variable("i"), Literal(1))),
                Block(If(Binary(BinaryOperator.Equal, Variable("i"), Literal(3)), Block(Return(Variable("i")))))),
            Exec(PrintInt(Literal(9))),
            Return(Literal(0)));
        FunctionDeclaration main = Function(
            EntryPoint.Name,
            false,
            [],
            Exec(PrintInt(Call("find"))),
            Exec(PrintInt(Literal(7))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(Program(main, find));

        Assert.Equal("3\n7\n", environment.Output);
    }

    [Fact]
    public void Calls_itself_recursively_with_own_parameters()
    {
        // Факториал: функция при n > 1 вызывает сама себя с уменьшенным параметром, у каждого вызова свой n.
        FunctionDeclaration factorial = Function(
            "fact",
            true,
            [Parameter("n")],
            If(Binary(BinaryOperator.LessEqual, Variable("n"), Literal(1)), Block(Return(Literal(1)))),
            Return(
                Binary(
                    BinaryOperator.Multiply,
                    Variable("n"),
                    Call("fact", Binary(BinaryOperator.Subtract, Variable("n"), Literal(1))))));
        FunctionDeclaration main = Function(EntryPoint.Name, false, [], Exec(PrintInt(Call("fact", Literal(10)))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(Program(main, factorial));

        Assert.Equal("3628800\n", environment.Output);
    }

    [Fact]
    public void Supports_mutual_recursion()
    {
        // is_even(n) и is_odd(n) вызывают друг друга; объявление is_odd стоит после первого вызова.
        FunctionDeclaration isEven = Function(
            "is_even",
            true,
            [Parameter("n")],
            If(Binary(BinaryOperator.Equal, Variable("n"), Literal(0)), Block(Return(Literal(1)))),
            Return(Call("is_odd", Binary(BinaryOperator.Subtract, Variable("n"), Literal(1)))));
        FunctionDeclaration isOdd = Function(
            "is_odd",
            true,
            [Parameter("n")],
            If(Binary(BinaryOperator.Equal, Variable("n"), Literal(0)), Block(Return(Literal(0)))),
            Return(Call("is_even", Binary(BinaryOperator.Subtract, Variable("n"), Literal(1)))));
        FunctionDeclaration main = Function(
            EntryPoint.Name,
            false,
            [],
            Exec(PrintInt(Call("is_even", Literal(10)))),
            Exec(PrintInt(Call("is_even", Literal(7)))));
        FakeEnvironment environment = new();

        new AstEvaluator(environment).Execute(Program(main, isEven, isOdd));

        Assert.Equal("1\n0\n", environment.Output);
    }

    [Fact]
    public void Reports_runtime_error_from_inside_loop_and_keeps_earlier_output()
    {
        ProgramNode program = ProgramOf(
            For(
                Declare("i", Literal(2)),
                null,
                Assign("i", Binary(BinaryOperator.Subtract, Variable("i"), Literal(1))),
                Block(Exec(PrintInt(Binary(BinaryOperator.Divide, Literal(10), Variable("i")))))));
        FakeEnvironment environment = new();

        Assert.Throws<RuntimeErrorException>(() => new AstEvaluator(environment).Execute(program));

        Assert.Equal("5\n10\n", environment.Output);
    }
}