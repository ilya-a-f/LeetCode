public class Solution
{
    public int MaximumSwap(int num)
    {
        var n = (int)Math.Log10(num) + 1;
        Span<char> buf = stackalloc char[n];
        num.TryFormat(buf, out _);

        var result = num;

        for (var i = 0; i < n - 1; i++)
        for (var j = i + 1; j < n; j++)
        {
            if (buf[j] > buf[i])
            {
                (buf[i], buf[j]) = (buf[j], buf[i]);
                result = Math.Max(result, int.Parse(buf));
                (buf[i], buf[j]) = (buf[j], buf[i]);
            }
        }

        return result;
    }
}