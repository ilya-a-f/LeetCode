public class Solution
{
    public double MinPrice(int[] prices, int[] discounts)
    {
        var result = 0d;
        Array.Sort(prices, (a, b) => b - a);
        Array.Sort(discounts, (a, b) => b - a);
        var n = Math.Min(prices.Length, discounts.Length);

        for (var i = 0; i < n; i++)
        {
            var (p, d) = (prices[i], discounts[i]);
            result += (p * (100d - d)) / 100d;
        }

        for (var j = n; j < prices.Length; j++)
            result += prices[j];

        return result;
    }
}