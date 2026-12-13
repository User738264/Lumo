using Lumo.Lexing.UnitTests.Helpers;

using Xunit;

namespace Lumo.Lexing.UnitTests;

public class LexerFloatLiteralTests
{
    public static TheoryData<string, double> ValidLiterals() => new()
    {
        { "0.5", 0.5 },
        { "3E-2", 0.03 },
        { "1.25e+2", 125.0 },
        { "9223372036854775808.0", 9223372036854775808.0 },
        { "5e-324", double.Epsilon },
    };

    public static TheoryData<string, string> InvalidLiterals() => new()
    {
        { "01.5", "вещественный литерал не может начинаться с нуля" },
        { "1e", "в показателе степени ожидается цифра" },
        { "2.5e+", "в показателе степени ожидается цифра" },
        { "3.0x", "после вещественного литерала не может сразу следовать буква или '_'" },
        { "1e3_0", "после вещественного литерала не может сразу следовать буква или '_'" },
        { "1e309", "вещественный литерал выходит за пределы типа float" },
    };

    [Theory]
    [MemberData(nameof(ValidLiterals))]
    public void Preserves_lexeme_position_and_binary64_value(string text, double expected)
    {
        Token token = LexerRunner.SingleToken(" " + text);

        Assert.Equal(TokenType.FloatLiteral, token.Type);
        Assert.Equal(text, token.Lexeme);
        Assert.Equal(new SourcePosition(1, 2), token.Position);
        Assert.Equal(expected, token.FloatValue);
    }

    [Theory]
    [MemberData(nameof(InvalidLiterals))]
    public void Reports_bad_number_at_its_start(string text, string expectedMessage)
    {
        LexicalErrorException error = LexerRunner.Error("  " + text);

        Assert.Equal(error.Position.FormatError(expectedMessage), error.Message);
        Assert.Equal(new SourcePosition(1, 3), error.Position);
    }
}