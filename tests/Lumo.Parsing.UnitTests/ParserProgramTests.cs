using Lumo.Ast;
using Lumo.Lexing;
using Lumo.Parsing.UnitTests.Helpers;

using Xunit;

namespace Lumo.Parsing.UnitTests;

public class ParserProgramTests
{
    public static TheoryData<string, string> ProgramCases()
    {
        return new TheoryData<string, string>
        {
            // Пустая функция main.
            { "func main() {}", "func main { }" },

            // Узлы параметров, чтения, объявления, присваивания и обе формы return.
            {
                "func twice(x: int) -> int { return x * 2; } func main() { var n: int = 1; n = twice(n); return; }",
                "func twice(x) -> int { return (* x 2); } func main { var n = 1; n = (call twice n); return; }"
            },
            {
                "type A = int[]; func f(a: A) -> A { (a[0]) = 1; return a; }",
                "type A = int[]; func f(a) -> A { (index a 0) = 1; return a; }"
            },

            // Несколько инструкций сохраняют порядок записи.
            { "func main() { 1; print_int(2); read_int(); }", "func main { 1; (call print_int 2); (call read_int); }" },

            // Круглые скобки вокруг цели присваивания допустимы и в дереве не остаются.
            { "func main() { var x: int = 1; (x) = 5; ((x)) = 6; }", "func main { var x = 1; x = 5; x = 6; }" },

            // Комментарии и переводы строк в дерево не попадают.
            { "/* начало */ func main() {\n  1 + 2; // сумма\n}", "func main { (+ 1 2); }" },
        };
    }

    public static TheoryData<string, string> StatementCases()
    {
        return new TheoryData<string, string>
        {
            // Ветвление без else и с else.
            { "func main() { if (1 < 2) { print_int(1); } }", "func main { if (< 1 2) { (call print_int 1); } }" },
            { "func main() { if (a == 1) { 1; } else { 2; } }", "func main { if (== a 1) { 1; } else { 2; } }" },

            // Цепочка else if раскрывается во вложенное ветвление в ветке else.
            {
                "func main() { if (a < 1) { 1; } else if (a < 2) { 2; } else { 3; } }",
                "func main { if (< a 1) { 1; } else if (< a 2) { 2; } else { 3; } }"
            },
            { "func main() { if (a < 1) { 1; } else if (a < 2) { 2; } }", "func main { if (< a 1) { 1; } else if (< a 2) { 2; } }" },

            // Цикл while, булев литерал в условии, break и continue.
            { "func main() { while (true) { break; } }", "func main { while true { break; } }" },
            { "func main() { while (i < 3) { i = i + 1; continue; } }", "func main { while (< i 3) { i = (+ i 1); continue; } }" },

            // Цикл for: объявление, присваивание или выражение в инициализации, любая часть заголовка может отсутствовать.
            {
                "func main() { for (var i: int = 0; i < 3; i = i + 1) { continue; } }",
                "func main { for (var i = 0; (< i 3); i = (+ i 1)) { continue; } }"
            },
            { "func main() { for (i = 0; i < 3; i = i + 1) {} }", "func main { for (i = 0; (< i 3); i = (+ i 1)) { } }" },
            { "func main() { for (; i < 3; step()) {} }", "func main { for (; (< i 3); (call step)) { } }" },
            { "func main() { for (;;) { break; } }", "func main { for (; ; ) { break; } }" },

            // Вложенные конструкции сохраняют порядок и вложенность.
            {
                "func main() { while (a < 9) { if (a == 3) { break; } else { a = a + 1; } } return; }",
                "func main { while (< a 9) { if (== a 3) { break; } else { a = (+ a 1); } } return; }"
            },
        };
    }

    [Theory]
    [MemberData(nameof(ProgramCases))]
    public void Builds_tree_for_program(string source, string expectedTree)
    {
        ProgramNode program = ParserRunner.Parse(source);

        Assert.Equal(expectedTree, AstPrinter.Print(program));
    }

    [Theory]
    [MemberData(nameof(StatementCases))]
    public void Builds_tree_for_branching_and_loop_statements(string source, string expectedTree)
    {
        ProgramNode program = ParserRunner.Parse(source);

        Assert.Equal(expectedTree, AstPrinter.Print(program));
    }

    [Fact]
    public void Builds_tree_without_semantically_validating_variable_names()
    {
        ProgramNode program = new Parser("func main() { missing; }").ParseProgram();

        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(Assert.Single(program.Functions[0].Body.Statements));
        VariableExpression variable = Assert.IsType<VariableExpression>(statement.Expression);
        Assert.Equal("missing", variable.Name);
    }

    [Fact]
    public void Allows_an_empty_program_node_to_be_constructed()
    {
        ProgramNode program = new([]);

        Assert.Empty(program.Functions);
        Assert.Equal(new SourcePosition(1, 1), program.Position);
    }

    [Fact]
    public void Stores_main_function_name_and_body()
    {
        ProgramNode program = ParserRunner.Parse("func main() { 1; 2; }");

        FunctionDeclaration main = program.Functions.Single(function => function.Name == EntryPoint.Name);
        Assert.Equal(EntryPoint.Name, main.Name);
        Assert.Equal(2, main.Body.Statements.Count);
    }

    [Fact]
    public void Records_positions_of_declarations_and_statements()
    {
        ProgramNode program = ParserRunner.Parse("func main() {\n  1 + 2;\n}");

        FunctionDeclaration function = program.Functions.Single(function => function.Name == EntryPoint.Name);
        Statement statement = Assert.Single(function.Body.Statements);
        Assert.Equal(new SourcePosition(1, 1), program.Position);
        Assert.Equal(new SourcePosition(1, 1), function.Position);
        Assert.Equal(new SourcePosition(1, 13), function.Body.Position);
        Assert.Equal(new SourcePosition(2, 3), statement.Position);
    }

    [Fact]
    public void Records_positions_of_expressions()
    {
        ProgramNode program = ParserRunner.Parse("func main() {\n  -1 + read_int();\n}");

        ExpressionStatement statement = Assert.IsType<ExpressionStatement>(
            Assert.Single(program.Functions.Single(function => function.Name == EntryPoint.Name).Body.Statements));
        BinaryExpression sum = Assert.IsType<BinaryExpression>(statement.Expression);
        UnaryExpression negation = Assert.IsType<UnaryExpression>(sum.Left);
        IntLiteralExpression one = Assert.IsType<IntLiteralExpression>(negation.Operand);
        CallExpression call = Assert.IsType<CallExpression>(sum.Right);
        Assert.Equal(new SourcePosition(2, 6), sum.Position);
        Assert.Equal(new SourcePosition(2, 3), negation.Position);
        Assert.Equal(new SourcePosition(2, 4), one.Position);
        Assert.Equal(new SourcePosition(2, 8), call.Position);
    }

    [Fact]
    public void Records_positions_of_branching_and_while_statements()
    {
        ProgramNode program = ParserRunner.Parse("func main() {\n  if (1 < 2) {\n  } else {\n  }\n  while (true) {\n    break;\n  }\n}");

        FunctionDeclaration main = program.Functions.Single(function => function.Name == EntryPoint.Name);
        IfStatement branch = Assert.IsType<IfStatement>(main.Body.Statements[0]);
        WhileStatement loop = Assert.IsType<WhileStatement>(main.Body.Statements[1]);
        BreakStatement jump = Assert.IsType<BreakStatement>(Assert.Single(loop.Body.Statements));
        Assert.Equal(new SourcePosition(2, 3), branch.Position);
        Assert.Equal(new SourcePosition(2, 9), branch.Condition.Position);
        Assert.Equal(new SourcePosition(2, 14), branch.ThenBranch.Position);
        Assert.Equal(new SourcePosition(3, 10), Assert.IsType<BlockStatement>(branch.ElseBranch).Position);
        Assert.Equal(new SourcePosition(5, 3), loop.Position);
        Assert.Equal(new SourcePosition(5, 10), loop.Condition.Position);
        Assert.Equal(new SourcePosition(6, 5), jump.Position);
    }

    [Fact]
    public void Records_positions_of_for_and_continue_statements()
    {
        ProgramNode program = ParserRunner.Parse("func main() {\n  for (;;) {\n    continue;\n  }\n}");

        FunctionDeclaration main = program.Functions.Single(function => function.Name == EntryPoint.Name);
        ForStatement loop = Assert.IsType<ForStatement>(Assert.Single(main.Body.Statements));
        ContinueStatement jump = Assert.IsType<ContinueStatement>(Assert.Single(loop.Body.Statements));
        Assert.Equal(new SourcePosition(2, 3), loop.Position);
        Assert.Equal(new SourcePosition(2, 12), loop.Body.Position);
        Assert.Equal(new SourcePosition(3, 5), jump.Position);
        Assert.Null(loop.Initializer);
        Assert.Null(loop.Condition);
        Assert.Null(loop.Step);
    }

    [Fact]
    public void Builds_for_header_parts_as_statements_and_expression()
    {
        ProgramNode program = ParserRunner.Parse("func main() { for (var i: int = 0; i < 3; i = i + 1) {} }");

        ForStatement loop = Assert.IsType<ForStatement>(Assert.Single(program.Functions[0].Body.Statements));
        Assert.IsType<VariableDeclarationStatement>(loop.Initializer);
        Assert.IsType<BinaryExpression>(loop.Condition);
        Assert.IsType<AssignmentStatement>(loop.Step);
    }

    [Fact]
    public void Builds_bool_literal_values()
    {
        ProgramNode program = ParserRunner.Parse("func main() { true; false; }");

        IReadOnlyList<Statement> statements = program.Functions[0].Body.Statements;
        BoolLiteralExpression first = Assert.IsType<BoolLiteralExpression>(Assert.IsType<ExpressionStatement>(statements[0]).Expression);
        BoolLiteralExpression second = Assert.IsType<BoolLiteralExpression>(Assert.IsType<ExpressionStatement>(statements[1]).Expression);
        Assert.True(first.Value);
        Assert.False(second.Value);
    }

    [Fact]
    public void Stops_with_compilation_error_before_returning_tree()
    {
        SyntaxErrorException error = ParserRunner.Error("func main() { 1 + ; }");

        Assert.Equal("Строка 1, столбец 19: ожидается выражение", error.Message);
        Assert.Equal(new SourcePosition(1, 19), error.Position);
    }
}