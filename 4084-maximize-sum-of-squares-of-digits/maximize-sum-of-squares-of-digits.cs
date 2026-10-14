public class Solution
{
    [System.Runtime.CompilerServices.SkipLocalsInit]
    public string MaxSumOfSquares(int num, int sum)
    {
        if (sum > 9 * num)
            return string.Empty;

        Span<char> result = stackalloc char[num];
        var (div, rem) = int.DivRem(sum, 9);
        result[..div].Fill('9');
        result[div..].Fill('0');

        if (rem != 0)
            result[div] = (char)(rem + '0');

        return new string(result);
    }
}