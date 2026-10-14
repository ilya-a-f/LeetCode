public class Solution
{
    public string MaxSumOfSquares(int num, int sum)
    {
        if (sum > 9 * num)
            return string.Empty;

        return string.Create(num, sum, (span, sum) =>
        {
            var (div, rem) = int.DivRem(sum, 9);
            span.Slice(0, div).Fill('9');

            if (div < span.Length)
            {
                span[div] = (char)(rem + '0');
                span.Slice(div + 1).Fill('0');
            }
        });
    }
}