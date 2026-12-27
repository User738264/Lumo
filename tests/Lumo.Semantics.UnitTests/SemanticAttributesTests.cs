using Lumo.Ast;
using Lumo.Semantics.UnitTests.Helpers;

using Xunit;

namespace Lumo.Semantics.UnitTests;

public class SemanticAttributesTests
{
    public static TheoryData<string, DataType> ExpressionTypes()
    {
        return new TheoryData<string, DataType>
        {
            { "7", DataType.Int },
            { "\"дом\" + to_string(n)", DataType.String },
            { "new Weights{}", DataType.FloatArray },
            { "copy(new Weights[1])", DataType.FloatArray },
            { "new Weights[1][0]", DataType.Float },
            { "len(new Weights{})", DataType.Int },
            { "n", DataType.Int },
            { "-n", DataType.Int },
            { "n * 2 + 1", DataType.Int },
            { "1.25", DataType.Float },
            { "-to_float(n) / 2.0", DataType.Float },
            { "to_int(read_float())", DataType.Int },
            { "n < 2 && !false || true", DataType.Bool },
            { "print_bool(true)", DataType.Void },

            // Тип вызова определяется описанием функции: встроенной или объявленной в программе.
            { "read_int()", DataType.Int },
            { "abs(n)", DataType.Int },
            { "answer()", DataType.Int },
            { "print_int(n)", DataType.Void },
            { "nothing()", DataType.Void },
            { "(nothing())", DataType.Void },

            // Сравнения и булевы литералы дают bool.
            { "true", DataType.Bool },
            { "false", DataType.Bool },
            { "n < 2", DataType.Bool },
            { "n + 1 >= 2 * n", DataType.Bool },
            { "n == answer()", DataType.Bool },
            { "n != -n", DataType.Bool },
        };
    }

    public static TheoryData<string, bool> FunctionBodyReturns()
    {
        return new TheoryData<string, bool>
        {
            // Возврат, в том числе во вложенном блоке или после других инструкций.
            { "return;", true },
            { "{ return; }", true },
            { "n = 1; return;", true },
            { "return; n = 1;", true },
            { "{ n = 1; }", false },
            { "", false },

            // Ветвление возвращает только тогда, когда есть else и обе ветки возвращают.
            { "if (n < 1) { return; } else { return; }", true },
            { "if (n < 1) { return; } else if (n < 2) { return; } else { return; }", true },
            { "if (n < 1) { return; }", false },
            { "if (n < 1) { return; } else { n = 2; }", false },
            { "if (n < 1) { n = 2; } else { return; }", false },
            { "if (n < 1) { return; } else if (n < 2) { return; }", false },

            // Циклы не возвращают никогда.
            { "while (true) { return; }", false },
            { "for (;;) { return; }", false },
            { "while (n < 1) { return; } return;", true },
        };
    }

    [Theory]
    [MemberData(nameof(ExpressionTypes))]
    public void Computes_result_type_of_expression_statement(string expression, DataType expectedType)
    {
        string source = "type Weights = float[]; func answer() -> int { return 42; } func nothing() {} func main() { var n: int = 1; " + expression + "; }";

        ProgramNode program = SemanticRunner.Analyze(source);

        FunctionDeclaration main = SemanticRunner.FindFunction(program, EntryPoint.Name);
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(main.Body.Statements[1]);
        Assert.Equal(expectedType, statement.Expression.ResultType);
    }

    [Theory]
    [MemberData(nameof(FunctionBodyReturns))]
    public void Computes_whether_function_body_always_returns(string body, bool expected)
    {
        string source = "func f(n: int) { " + body + " } func main() {}";

        ProgramNode program = SemanticRunner.Analyze(source);

        Assert.Equal(expected, SemanticRunner.FindFunction(program, "f").Body.AlwaysReturns);
    }

    [Fact]
    public void Leaves_always_returns_false_before_analysis()
    {
        ProgramNode program = SemanticRunner.Parse("func main() { return; }");

        FunctionDeclaration main = SemanticRunner.FindFunction(program, EntryPoint.Name);
        Assert.False(Assert.Single(main.Body.Statements).AlwaysReturns);
    }

    [Fact]
    public void Leaves_result_type_unknown_before_analysis()
    {
        ProgramNode program = SemanticRunner.Parse("func main() { 1 + 2; }");

        FunctionDeclaration main = SemanticRunner.FindFunction(program, EntryPoint.Name);
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(main.Body.Statements));
        Assert.Equal(DataType.Unknown, statement.Expression.ResultType);
    }

    [Fact]
    public void Binds_names_to_the_nearest_visible_declaration()
    {
        const string source = """
            func main() {
                var x: int = 1;
                { var x: int = x + 1; x = 5; print_int(x); }
                x = 2;
            }
            """;

        ProgramNode program = SemanticRunner.Analyze(source);

        FunctionDeclaration main = SemanticRunner.FindFunction(program, EntryPoint.Name);
        VariableDeclarationStatement outer = Assert.IsType<VariableDeclarationStatement>(main.Body.Statements[0]);
        BlockStatement block = Assert.IsType<BlockStatement>(main.Body.Statements[1]);
        AssignmentStatement outerAssignment = Assert.IsType<AssignmentStatement>(main.Body.Statements[2]);
        VariableDeclarationStatement inner = Assert.IsType<VariableDeclarationStatement>(block.Statements[0]);
        AssignmentStatement innerAssignment = Assert.IsType<AssignmentStatement>(block.Statements[1]);
        ExpressionStatement print = Assert.IsType<ExpressionStatement>(block.Statements[2]);
        BinaryExpression sum = Assert.IsType<BinaryExpression>(inner.Initializer);
        VariableExpression initializerRead = Assert.IsType<VariableExpression>(sum.Left);
        CallExpression printCall = Assert.IsType<CallExpression>(print.Expression);
        VariableExpression printedRead = Assert.IsType<VariableExpression>(Assert.Single(printCall.Arguments));
        Assert.Same(outer, initializerRead.Target);
        Assert.Same(inner, innerAssignment.Target);
        Assert.Same(inner, printedRead.Target);
        Assert.Same(outer, outerAssignment.Target);
    }

    [Fact]
    public void Binds_for_loop_variable_in_condition_step_and_body()
    {
        const string source = "func main() { for (var i: int = 0; i < 3; i = i + 1) { print_int(i); } }";

        ProgramNode program = SemanticRunner.Analyze(source);

        ForStatement loop = Assert.IsType<ForStatement>(Assert.Single(SemanticRunner.FindFunction(program, EntryPoint.Name).Body.Statements));
        VariableDeclarationStatement declaration = Assert.IsType<VariableDeclarationStatement>(loop.Initializer);
        BinaryExpression condition = Assert.IsType<BinaryExpression>(loop.Condition);
        AssignmentStatement step = Assert.IsType<AssignmentStatement>(loop.Step);
        ExpressionStatement print = Assert.IsType<ExpressionStatement>(Assert.Single(loop.Body.Statements));
        CallExpression printCall = Assert.IsType<CallExpression>(print.Expression);
        Assert.Same(declaration, Assert.IsType<VariableExpression>(condition.Left).Target);
        Assert.Same(declaration, step.Target);
        Assert.Same(declaration, Assert.IsType<VariableExpression>(Assert.Single(printCall.Arguments)).Target);
    }

    [Fact]
    public void Binds_name_in_loop_body_to_the_shadowing_declaration()
    {
        const string source = "func main() { for (var i: int = 0; i < 1; i = i + 1) { var i: int = 5; print_int(i); } }";

        ProgramNode program = SemanticRunner.Analyze(source);

        ForStatement loop = Assert.IsType<ForStatement>(Assert.Single(SemanticRunner.FindFunction(program, EntryPoint.Name).Body.Statements));
        VariableDeclarationStatement inner = Assert.IsType<VariableDeclarationStatement>(loop.Body.Statements[0]);
        ExpressionStatement print = Assert.IsType<ExpressionStatement>(loop.Body.Statements[1]);
        CallExpression printCall = Assert.IsType<CallExpression>(print.Expression);
        Assert.Same(inner, Assert.IsType<VariableExpression>(Assert.Single(printCall.Arguments)).Target);
    }

    [Fact]
    public void Binds_name_in_function_body_to_its_parameter()
    {
        ProgramNode program = SemanticRunner.Analyze("func twice(x: int) -> int { return x * 2; } func main() {}");

        FunctionDeclaration twice = SemanticRunner.FindFunction(program, "twice");
        ReturnStatement statement = Assert.IsType<ReturnStatement>(Assert.Single(twice.Body.Statements));
        BinaryExpression product = Assert.IsType<BinaryExpression>(statement.Value);
        VariableExpression read = Assert.IsType<VariableExpression>(product.Left);
        Assert.Same(Assert.Single(twice.Parameters), read.Target);
    }
}