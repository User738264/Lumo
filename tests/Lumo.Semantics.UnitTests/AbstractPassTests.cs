using Lumo.Ast;
using Lumo.Semantics.UnitTests.Helpers;

using Xunit;

namespace Lumo.Semantics.UnitTests;

public class AbstractPassTests
{
    [Fact]
    public void Visits_every_kind_of_node_in_source_order_by_default()
    {
        const string source = "func twice(x: int) -> int { return x * 2; } func main() { var n: int = -1; n = twice(n); print_int(n); print_float(0.25); }";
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
            "ExpressionStatement",
            "CallExpression",
            "FloatLiteralExpression",
        };
        Assert.Equal(expected, pass.Visited);
    }

    [Fact]
    public void Visits_branching_and_loop_nodes_in_source_order_by_default()
    {
        const string source = "func main() { if (true) { } else { } while (false) { break; } for (var i: int = 0; i < 1; i = i + 1) { continue; } }";
        ProgramNode program = SemanticRunner.Parse(source);
        RecordingPass pass = new();

        pass.Run(program);

        string[] expected =
        {
            "ProgramNode",
            "FunctionDeclaration",
            "BlockStatement",
            "IfStatement",
            "BoolLiteralExpression",
            "BlockStatement",
            "BlockStatement",
            "WhileStatement",
            "BoolLiteralExpression",
            "BlockStatement",
            "BreakStatement",
            "ForStatement",
            "VariableDeclarationStatement",
            "IntLiteralExpression",
            "BinaryExpression",
            "VariableExpression",
            "IntLiteralExpression",
            "AssignmentStatement",
            "BinaryExpression",
            "VariableExpression",
            "IntLiteralExpression",
            "BlockStatement",
            "ContinueStatement",
        };
        Assert.Equal(expected, pass.Visited);
    }

    [Fact]
    public void Visits_for_without_header_parts_without_failing()
    {
        ProgramNode program = SemanticRunner.Parse("func main() { for (;;) { } }");
        RecordingPass pass = new();

        pass.Run(program);

        string[] expected =
        {
            "ProgramNode",
            "FunctionDeclaration",
            "BlockStatement",
            "ForStatement",
            "BlockStatement",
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