using Lumo.Ast;
using Lumo.Semantics.UnitTests.Helpers;

using Xunit;

namespace Lumo.Semantics.UnitTests;

public class FunctionTableTests
{
    [Fact]
    public void Finds_added_function_by_name()
    {
        ProgramNode program = SemanticRunner.Parse("func first() {} func second() {}");
        FunctionTable table = new();
        FunctionDeclaration second = SemanticRunner.FindFunction(program, "second");
        _ = table.TryAdd(SemanticRunner.FindFunction(program, "first"));
        _ = table.TryAdd(second);

        FunctionDeclaration? found = table.Find("second");

        Assert.Same(second, found);
    }

    [Fact]
    public void Rejects_second_function_with_the_same_name()
    {
        ProgramNode program = SemanticRunner.Parse("func f() {} func f(x: int) {}");
        FunctionTable table = new();
        _ = table.TryAdd(program.Functions[0]);

        bool added = table.TryAdd(program.Functions[1]);

        Assert.False(added);
        Assert.Same(program.Functions[0], table.Find("f"));
    }

    [Fact]
    public void Remembers_conflicting_name()
    {
        FunctionTable table = new();

        table.MarkConflicting("f");

        Assert.True(table.IsConflicting("f"));
    }

    [Fact]
    public void Returns_null_for_unknown_function()
    {
        FunctionTable table = new();

        FunctionDeclaration? found = table.Find("missing");

        Assert.Null(found);
    }
}