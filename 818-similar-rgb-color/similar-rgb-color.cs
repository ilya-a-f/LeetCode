using static System.Globalization.NumberStyles;

public class Solution
{
    public string SimilarRGB(ReadOnlySpan<char> color)
    {
        Span<char> buf = stackalloc char[7];

        for (var i = 1; i <= 5; i += 2)
        {
            var hex = color.Slice(i, 2);
            var src = Parse(hex[0]) * 16 + Parse(hex[1]);
            var low = 17 * (src / 17);
            var hgh = 17 * (src / 17 + 1);
            var dst = (hgh - src < src - low) ? hgh : low;
            buf[i] = buf[i + 1] = Format(dst / 16);

        }

        buf[0] = '#';
        return new string(buf);

        int Parse(char c) => c <= '9' ? c - '0' : c - 'a' + 10;

        char Format(int n) => (char)(n <= 9 ? n + '0' : n + 'a' - 10);
    }
}