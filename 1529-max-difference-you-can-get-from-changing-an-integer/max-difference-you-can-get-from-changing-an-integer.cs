public class Solution
{
    public int MaxDiff(int num)
    {
        var max = num;
        var min = num;
        var str = num.ToString();
        Span<char> buf = stackalloc char[str.Length];

        for (var f = '0'; f <= '9'; f++)
        for (var t = '0'; t <= '9'; t++)
        {
            if (f != str[0] || t != '0')
            {
                num.TryFormat(buf, out _);
                buf.Replace(f, t);
                var parsed = int.Parse(buf);
                max = int.Max(max, parsed);
                min = int.Min(min, parsed);
            }
        }

        return max - min;
    }
}