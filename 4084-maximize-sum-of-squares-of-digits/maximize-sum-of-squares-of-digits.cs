public class Solution
{
    [System.Runtime.CompilerServices.SkipLocalsInit]
    public string MaxSumOfSquares(int num, int sum)
    {
        if (sum > 9 * num)
            return string.Empty;

        return string.Create(num, sum, (span, sum) =>
        {
            var (div, rem) = int.DivRem(sum, 9);
            span[..div].Fill('9');
            span[div..].Fill('0');

            if (rem != 0)
                span[div] = (char)(rem + '0');
        });
    }
}