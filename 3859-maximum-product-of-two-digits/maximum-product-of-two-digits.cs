public class Solution
{
    public int MaxProduct(int n)
    {
        var max1 = int.MinValue;
        var max2 = int.MinValue;

        for (; n > 0; n /= 10)
        {
            var digit = n % 10;
            max2 = Math.Max(max2, Math.Min(max1, digit));
            max1 = Math.Max(max1, digit);
        }

        return max1 * max2;
    }
}