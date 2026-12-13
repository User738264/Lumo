using Xunit;

namespace Lumo.Execution.UnitTests;

public class LargeStackRunnerTests
{
    [Fact]
    public void Returns_result_of_the_action()
    {
        int result = LargeStackRunner.Run(() => 42);

        Assert.Equal(42, result);
    }

    [Fact]
    public void Runs_the_action_that_has_no_result()
    {
        bool executed = false;

        LargeStackRunner.Run(() =>
        {
            executed = true;
        });

        Assert.True(executed);
    }

    [Fact]
    public void Rethrows_exception_of_the_action_with_the_same_type_and_message()
    {
        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => LargeStackRunner.Run(FailWithMessage));

        Assert.Equal("сбой в потоке", error.Message);
    }

    [Fact]
    public void Gives_the_action_a_stack_that_is_deep_enough_for_a_million_nested_calls()
    {
        int depth = LargeStackRunner.Run(() => CountDown(1_000_000));

        Assert.Equal(1_000_000, depth);
    }

    private static void FailWithMessage()
    {
        throw new InvalidOperationException("сбой в потоке");
    }

    // Рекурсия не сводится к циклу, поэтому глубина вызовов равна числу, а стека обычного потока на неё не хватает.
    private static int CountDown(int remaining)
    {
        return remaining == 0 ? 0 : 1 + CountDown(remaining - 1);
    }
}