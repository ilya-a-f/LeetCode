public class Solution
{
    public string MaxSumOfSquares(int num, int sum)
    {
        if (sum > 9 * num)
            return string.Empty;

        var result = new char[num];
        var (div, rem) = int.DivRem(sum, 9);
        result.AsSpan(..div).Fill('9');
        result.AsSpan(div..).Fill('0');

        if (rem != 0)
            result[div] = (char)(rem + '0');

        return new string(result);
    }
}