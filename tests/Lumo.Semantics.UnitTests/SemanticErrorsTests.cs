using Lumo.Lexing;

using Xunit;

namespace Lumo.Semantics.UnitTests;

public class SemanticErrorsTests
{
    [Fact]
    public void Does_nothing_without_reported_violations()
    {
        SemanticErrors errors = new();

        Exception? failure = Record.Exception(errors.ThrowFirstIfAny);

        Assert.Null(failure);
    }

    [Fact]
    public void Throws_violation_with_the_smallest_position()
    {
        SemanticErrors errors = new();
        errors.Report("поздняя строка", new SourcePosition(3, 1));
        errors.Report("поздний столбец", new SourcePosition(2, 9));
        errors.Report("раннее нарушение", new SourcePosition(2, 4));

        SemanticException error = Assert.Throws<SemanticException>(errors.ThrowFirstIfAny);

        Assert.Equal(new SourcePosition(2, 4), error.Position);
        Assert.Equal("Строка 2, столбец 4: раннее нарушение", error.Message);
    }

    [Fact]
    public void Prefers_violation_reported_first_when_positions_are_equal()
    {
        SemanticErrors errors = new();
        errors.Report("первое", new SourcePosition(1, 5));
        errors.Report("второе", new SourcePosition(1, 5));

        SemanticException error = Assert.Throws<SemanticException>(errors.ThrowFirstIfAny);

        Assert.Equal("Строка 1, столбец 5: первое", error.Message);
    }
}