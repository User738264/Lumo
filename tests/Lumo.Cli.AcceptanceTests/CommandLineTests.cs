using Lumo.Cli.AcceptanceTests.Helpers;

using Xunit;

namespace Lumo.Cli.AcceptanceTests;

public class CommandLineTests
{
    public static TheoryData<string, string> UnreadablePaths()
    {
        string missingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "missing.lumo");
        string directoryPath = Path.TrimEndingDirectorySeparator(Path.GetTempPath());
        return new TheoryData<string, string>
        {
            // Файл не существует.
            { missingPath, $"файл '{missingPath}' не найден" },

            // Вместо файла указан каталог, который нельзя прочитать как файл. Завершающий разделитель убран:
            // с ним Windows считает путь несуществующим файлом, а не каталогом.
            { directoryPath, $"нет доступа к файлу '{directoryPath}'" },

            // Путь пуст и не может быть открыт.
            { "", "не удалось прочитать файл ''" },
        };
    }

    [Fact]
    public void Prints_usage_without_arguments()
    {
        CliResult result = CliRunner.RunCommand([], "");

        Assert.Equal(CliResult.Failure("", "Использование: lumo <файл.lumo>"), result);
    }

    [Theory]
    [MemberData(nameof(UnreadablePaths))]
    public void Reports_unreadable_file(string path, string expectedError)
    {
        CliResult result = CliRunner.RunCommand([path], "");

        Assert.Equal(CliResult.Failure("", expectedError), result);
    }
}