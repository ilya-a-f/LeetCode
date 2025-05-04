public class Solution
{
    public int MaxProduct(int n)
    {
        var max1 = int.MinValue;
        var max2 = int.MinValue;

        for (; n > 0; n /= 10)
        {
            max2 = Math.Max(max2, Math.Min(max1, n % 10));
            max1 = Math.Max(max1, n % 10);
        }

        return max1 * max2;
    }
}