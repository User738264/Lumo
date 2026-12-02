using Lumo.Ast;
using Lumo.Semantics.UnitTests.Helpers;

using Xunit;

namespace Lumo.Semantics.UnitTests;

public class AbstractPassTests
{
    [Fact]
    public void Visits_every_kind_of_node_in_source_order_by_default()
    {
        const string source = "func twice(x: int) -> int { return x * 2; } func main() { var n: int = -1; n = twice(n); print_int(n); }";
        ProgramNode program = SemanticRunner.Parse(source);
        RecordingPass pass = new();

        pass.Run(program);

        string[] expected =
        {
            "ProgramNode",
            "FunctionDeclaration",
            "Parameter",
            "BlockStatement",
            "ReturnStatement",
            "BinaryExpression",
            "VariableExpression",
            "IntLiteralExpression",
            "FunctionDeclaration",
            "BlockStatement",
            "VariableDeclarationStatement",
            "UnaryExpression",
            "IntLiteralExpression",
            "AssignmentStatement",
            "CallExpression",
            "VariableExpression",
            "ExpressionStatement",
            "CallExpression",
            "VariableExpression",
        };
        Assert.Equal(expected, pass.Visited);
    }

    [Fact]
    public void Visits_nothing_below_a_return_without_value()
    {
        ProgramNode program = SemanticRunner.Parse("func main() { return; }");
        RecordingPass pass = new();

        pass.Run(program);

        string[] expected =
        {
            "ProgramNode",
            "FunctionDeclaration",
            "BlockStatement",
            "ReturnStatement",
        };
        Assert.Equal(expected, pass.Visited);
    }
}