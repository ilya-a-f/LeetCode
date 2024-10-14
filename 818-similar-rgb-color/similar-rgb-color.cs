using static System.Globalization.NumberStyles;

public class Solution
{
    public string SimilarRGB(ReadOnlySpan<char> color)
    {
        Span<char> buf = stackalloc char[7];
        Span<int> pos = stackalloc[] { 1, 3, 5 };

        foreach (var i in pos)
        {
            var hex = color.Slice(i, 2);
            var src = int.Parse(hex, HexNumber);
            var low = 17 * (src / 17);
            var hgh = 17 * (src / 17 + 1);
            var dst = (hgh - src < src - low) ? hgh : low;
            dst.TryFormat(buf[i..], out _, "x2");
        }

        buf[0] = '#';
        return new string(buf);
    }
}