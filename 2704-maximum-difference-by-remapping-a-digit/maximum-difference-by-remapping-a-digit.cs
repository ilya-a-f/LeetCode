public class Solution
{
    public int MinMaxDifference(int num)
    {
        var digits = (int)Math.Log10(num) + 1;
        Span<char> buf = stackalloc char[digits];
        return GetMax(buf) - GetMin(buf);

        int GetMax(Span<char> buf)
        {
            num.TryFormat(buf, out _);
            var idx = buf.IndexOfAnyExcept('9');
            if (idx >= 0)
                buf.Replace(buf[idx], '9');

            return int.Parse(buf);
        }

        int GetMin(Span<char> buf)
        {
            num.TryFormat(buf, out _);
            buf.Replace(buf[0], '0');
            return int.Parse(buf);
        }
    }
}