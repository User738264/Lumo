using Lumo.Execution;
using Lumo.Lexing;
using Lumo.Parsing;
using Lumo.Semantics;

namespace Lumo.Cli;

/// <summary>Консольный интерпретатор Lumo.</summary>
public static class Program
{
    public static int Main(string[] args) => Run(args, Console.In, Console.Out, Console.Error);

    /// <summary>Запускает CLI с подменяемыми потоками для приёмочных тестов.</summary>
    public static int Run(string[] args, TextReader input, TextWriter output, TextWriter error)
    {
        if (args.Length != 1)
        {
            error.WriteLine("Использование: lumo <файл.lumo>");
            return 1;
        }

        string path = args[0];
        string text;
        try
        {
            text = SourceFile.ReadAllText(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
            or ArgumentException or NotSupportedException)
        {
            // Тексты исключений ввода-вывода формирует .NET на английском, поэтому сообщение составляется здесь.
            error.WriteLine(DescribeReadFailure(path, exception));
            return 1;
        }

        try
        {
            Interpreter.Run(text, new TextStreamEnvironment(input, output));
            return 0;
        }
        catch (Exception exception) when (exception is LexicalErrorException or CompilationException
            or SemanticException or RuntimeErrorException)
        {
            error.WriteLine(exception.Message);
            return 1;
        }
    }

    private static string DescribeReadFailure(string path, Exception exception)
    {
        return exception switch
        {
            FileNotFoundException or DirectoryNotFoundException => $"файл '{path}' не найден",
            UnauthorizedAccessException => $"нет доступа к файлу '{path}'",
            _ => $"не удалось прочитать файл '{path}'",
        };
    }
}