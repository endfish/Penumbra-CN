using System.Text;

namespace Penumbra.GameData.Actors;

internal static class ChineseNames
{
    // CN characters and retainers have a single name. Keep upstream validation for two-part names.
    internal static bool Valid(ReadOnlySpan<byte> name)
    {
        if (name.Length is 0 or > 18)
            return false;
        Span<char> chars = stackalloc char[18];
        var length = Encoding.UTF8.GetChars(name, chars);
        return Valid(chars[..length]);
    }

    internal static bool Valid(ReadOnlySpan<char> name)
    {
        if (name.Length is 0 or > 6 || char.IsAsciiLetterLower(name[0]))
            return false;
        foreach (var ch in name)
            if (!char.IsAsciiLetter(ch) && ch != '·' && (ch < '\u4e00' || ch > '\u9fff'))
                return false;
        return true;
    }
}
