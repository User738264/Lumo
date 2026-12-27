using Lumo.Cli.AcceptanceTests.Helpers;

using Xunit;

namespace Lumo.Cli.AcceptanceTests;

public class SieveOfEratosthenesTests
{
    public static TheoryData<string, string> Limits()
    {
        return new TheoryData<string, string>
        {
            // N само является простым числом и должно попасть в вывод.
            { "11", "2\n3\n5\n7\n11\n" },

            // N равно квадрату простого числа: просеивание обязано включать корень из N.
            { "49", "2\n3\n5\n7\n11\n13\n17\n19\n23\n29\n31\n37\n41\n43\n47\n" },
            { "100", "2\n3\n5\n7\n11\n13\n17\n19\n23\n29\n31\n37\n41\n43\n47\n53\n59\n61\n67\n71\n73\n79\n83\n89\n97\n" },
        };
    }

    [Theory]
    [MemberData(nameof(Limits))]
    public void Prints_primes_up_to_limit(string limit, string expectedOutput)
    {
        TestProgram program = TestProgram.Load("sieve_of_eratosthenes");

        CliResult result = CliRunner.RunCommand([program.SourcePath], limit);

        Assert.Equal(new CliResult(0, expectedOutput, ""), result);
    }
}