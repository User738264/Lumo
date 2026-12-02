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
            // Литерал, чтение переменной и арифметические операции дают число.
            { "7", DataType.Int },
            { "n", DataType.Int },
            { "-n", DataType.Int },
            { "n * 2 + 1", DataType.Int },

            // Тип вызова определяется описанием функции: встроенной или объявленной в программе.
            { "read_int()", DataType.Int },
            { "abs(n)", DataType.Int },
            { "answer()", DataType.Int },
            { "print_int(n)", DataType.Void },
            { "nothing()", DataType.Void },
            { "(nothing())", DataType.Void },
        };
    }

    [Theory]
    [MemberData(nameof(ExpressionTypes))]
    public void Computes_result_type_of_expression_statement(string expression, DataType expectedType)
    {
        string source = "func answer() -> int { return 42; } func nothing() {} func main() { var n: int = 1; " + expression + "; }";

        ProgramNode program = SemanticRunner.Analyze(source);

        FunctionDeclaration main = SemanticRunner.FindFunction(program, EntryPoint.Name);
        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(main.Body.Statements[1]);
        Assert.Equal(expectedType, statement.Expression.ResultType);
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