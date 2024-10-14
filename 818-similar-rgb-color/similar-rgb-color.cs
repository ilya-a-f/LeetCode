using static System.Globalization.NumberStyles;

public class Solution
{
    public string SimilarRGB(ReadOnlySpan<char> color)
    {
        Span<char> result = stackalloc char[7];

        for (var i = 1; i < color.Length; i += 2)
        {
            var @old = int.Parse(color[i..(i + 2)], HexNumber);
            var lo = 17 * (@old / 17);
            var hi = 17 * (@old / 17 + 1);
            var @new = hi - @old < @old - lo ? hi : lo;
            @new.TryFormat(result[i..], out _, "x2");
        }

        result[0] = '#';
        return new string(result);
    }
}