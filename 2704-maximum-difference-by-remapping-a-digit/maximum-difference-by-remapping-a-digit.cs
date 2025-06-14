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
            var str = num.ToString();
            return int.Parse(str.Replace(str[0], '0'));
            
        }
    }
}