using System.Text;

namespace Lumo.Lexing.UnitTests.Helpers;

/// <summary>
///  Представляет временный файл, создаваемый на время работы теста.
/// </summary>
public sealed class TempFile : IDisposable
{
    private TempFile(string path)
    {
        Path = path;
    }

    public string Path { get; }

    public static TempFile Create(string contents, bool withBom = true)
    {
        string path = System.IO.Path.GetTempFileName();
        File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: withBom));
        return new TempFile(path);
    }

    public void Dispose()
    {
        File.Delete(Path);
    }
}