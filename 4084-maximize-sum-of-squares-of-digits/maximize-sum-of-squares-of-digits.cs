public class Solution
{
    public string MaxSumOfSquares(int num, int sum)
    {
        if (sum > 9 * num) return string.Empty;

        return string.Create(num, sum, (buf, sum) =>
        {
            var (div, rem) = int.DivRem(sum, 9);
            buf.Slice(0, div).Fill('9');

            if (div < buf.Length)
                buf[div] = (char)(rem + '0');

            if (div + 1 < buf.Length)
                buf.Slice(div + 1).Fill('0');
        });
    }
}