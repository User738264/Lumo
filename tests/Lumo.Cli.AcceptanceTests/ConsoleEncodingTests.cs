using System.Diagnostics;
using System.Text;

using Lumo.Cli.AcceptanceTests.Helpers;

using Xunit;

namespace Lumo.Cli.AcceptanceTests;

public class ConsoleEncodingTests
{
    // CliRunner подменяет потоки, поэтому кодировку проверяет только запуск интерпретатора отдельным процессом.
    [Fact]
    public void Reads_and_writes_redirected_streams_in_utf8()
    {
        TestProgram program = TestProgram.Load("word_parts");
        UTF8Encoding utf8 = new(false);
        ProcessStartInfo start = new("dotnet", [Path.Combine(AppContext.BaseDirectory, "lumo.dll"), program.SourcePath])
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            StandardInputEncoding = utf8,
            StandardOutputEncoding = utf8,
        };

        using Process process = Process.Start(start)!;
        process.StandardInput.Write(program.Input);
        process.StandardInput.Close();
        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        Assert.Equal(0, process.ExitCode);
        Assert.Equal(program.ExpectedResult.Output, output);
    }
}