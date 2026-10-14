public class Solution
{
    public string MaxSumOfSquares(int num, int sum)
    {
        if (sum > 9 * num)
            return string.Empty;

        return string.Create(num, sum, (span, sum) =>
        {
            var (div, rem) = int.DivRem(sum, 9);

            for (var i = 0; i < div; i++)
                span[i] = '9';

            if (div < span.Length)
                span[div] = (char)(rem + '0');

            for (var i = div + 1; i < span.Length; i++)
                span[i] = '0';
        });
    }
}