public class Solution
{
    public int MinMaxDifference(int num)
    {
        var max = GetMax();
        var min = GetMin();
        return max - min;

        int GetMax()
        {
            var digits = (int)Math.Log10(num) + 1;
            Span<char> buf = stackalloc char[digits];
            num.TryFormat(buf, out _);
            var idx = buf.IndexOfAnyExcept('9');
            if (idx != -1)
                buf.Replace(buf[idx], '9');
            return int.Parse(buf);
        }

        int GetMin()
        {
            var digits = (int)Math.Log10(num) + 1;
            Span<char> buf = stackalloc char[digits];
            num.TryFormat(buf, out _);
            buf.Replace(buf[0], '0');
            return int.Parse(buf);    
        }
    }
}