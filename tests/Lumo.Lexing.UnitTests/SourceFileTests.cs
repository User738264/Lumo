using Lumo.Lexing.UnitTests.Helpers;

using Xunit;

namespace Lumo.Lexing.UnitTests;

public class SourceFileTests
{
    public static TheoryData<string, bool> Utf8Files() => new()
    {
        { "func main() -> int { return 0; }", false },
        { "var x: int = 1;", true },
        { "print_string(\"привет\");", true },
    };

    [Theory]
    [MemberData(nameof(Utf8Files))]
    public void Reads_contents_of_utf8_file(string contents, bool withBom)
    {
        using TempFile file = TempFile.Create(contents, withBom);

        string text = SourceFile.ReadAllText(file.Path);

        Assert.Equal(contents, text);
    }

    [Fact]
    public void Can_tokenize_text_loaded_from_file()
    {
        const string contents = "var x: int = 42;";
        using TempFile file = TempFile.Create(contents);

        IReadOnlyList<TokenType> actualTypes = LexerRunner.TokenTypes(SourceFile.ReadAllText(file.Path));

        TokenType[] expectedTypes =
        [
            TokenType.KeywordVar,
            TokenType.Identifier,
            TokenType.Colon,
            TokenType.KeywordInt,
            TokenType.Assign,
            TokenType.IntLiteral,
            TokenType.Semicolon,
        ];
        Assert.Equal(expectedTypes, actualTypes);
    }
}