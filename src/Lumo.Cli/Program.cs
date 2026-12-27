using System.Text;

using Lumo.Execution;
using Lumo.Lexing;
using Lumo.Parsing;
using Lumo.Semantics;

namespace Lumo.Cli;

/// <summary>Консольный интерпретатор Lumo.</summary>
public static class Program
{
    public static int Main(string[] args)
    {
        if (!OperatingSystem.IsWindows())
        {
            return Run(args, Console.In, Console.Out, Console.Error);
        }

        // Кодовая страница консоли Windows (на русской системе 866) искажает символы, которых в ней нет.
        // Поэтому консоль работает в UTF-16, а перенаправленные в файл или канал потоки — в UTF-8.
        Console.InputEncoding = Encoding.Unicode;
        Console.OutputEncoding = Encoding.Unicode;
        TextReader input = Console.IsInputRedirected
            ? new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(false))
            : Console.In;
        TextWriter output = Console.IsOutputRedirected ? OpenUtf8Writer(Console.OpenStandardOutput()) : Console.Out;
        TextWriter error = Console.IsErrorRedirected ? OpenUtf8Writer(Console.OpenStandardError()) : Console.Error;
        return Run(args, input, output, error);
    }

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
        catch (Exception exception) when (exception is LexicalErrorException or SyntaxErrorException
            or SemanticException or RuntimeErrorException)
        {
            error.WriteLine(exception.Message);
            return 1;
        }
    }

    // AutoFlush сохраняет порядок вывода и сообщений об ошибках, если они направлены в один файл.
    private static StreamWriter OpenUtf8Writer(Stream stream)
    {
        return new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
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