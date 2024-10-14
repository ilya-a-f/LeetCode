using static System.Globalization.NumberStyles;

public class Solution
{
    static Solution()
    {
        Span<char> buf = stackalloc char[7];
    }

    public string SimilarRGB(ReadOnlySpan<char> color)
    {
        Span<char> buf = stackalloc char[7];

        for (var i = 1; i < color.Length; i += 2)
        {
            var hex = color.Slice(i, 2);
            var src = int.Parse(hex, HexNumber);
            var low = src / 17 * 17;
            var hgh = low + 17;
            var dst = (hgh - src < src - low) ? low + 17 : low;
            dst.TryFormat(buf[i..], out _, "x2");
        }

        buf[0] = '#';
        return new string(buf);
    }
}