public class Solution
{
    public int MaxProduct(int n)
    {
        var max1 = 0;
        var max2 = 0;

        for (; n > 0; n /= 10)
        {
            var d = n % 10;
            max2 = Math.Max(max2, Math.Min(max1, d));
            max1 = Math.Max(max1, d);
        }

        return max1 * max2;
    }
}