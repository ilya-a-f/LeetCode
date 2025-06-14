public class Solution
{
    public int MinMaxDifference(int num)
    {
        var digits = (int)Math.Log10(num) + 1;
        Span<char> buf = stackalloc char[digits];
        var max = GetMax(buf);
        var min = GetMin(buf);
        return max - min;

        int GetMax(Span<char> buf)
        {
            num.TryFormat(buf, out _);

            foreach (var c in buf)
            {
                if (c != '9')
                {
                    buf.Replace(c, '9');
                    return int.Parse(buf);
                }
            }

            return num;
        }

        int GetMin(Span<char> buf)
        {
            num.TryFormat(buf, out _);
            buf.Replace(buf[0], '0');
            return int.Parse(buf);
        }
    }
}