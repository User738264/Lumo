using System.Text;

using Lumo.Lexing;

namespace Lumo.Execution;

/// <summary>Операции над строками в скалярных значениях Unicode.</summary>
internal static class StringOperations
{
    public static int Length(string text) => text.EnumerateRunes().Count();

    public static string Substring(string text, long start, long count, SourcePosition position)
    {
        int offset = Utf16Length(text, start, position);
        int length = Utf16Length(text.AsSpan(offset), count, position);
        return text.Substring(offset, length);
    }

    // Число кодовых единиц UTF-16, занимаемых первыми count скалярными значениями Unicode.
    private static int Utf16Length(ReadOnlySpan<char> text, long count, SourcePosition position)
    {
        int offset = 0;
        foreach (Rune rune in text.EnumerateRunes())
        {
            if (count <= 0)
            {
                break;
            }

            offset += rune.Utf16SequenceLength;
            --count;
        }

        if (count != 0)
        {
            throw new RuntimeErrorException("границы подстроки вне строки", position);
        }

        return offset;
    }
}