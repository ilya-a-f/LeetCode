public class Solution
{
    public double MinPrice(int[] prices, int[] discounts)
    {
        double result = 0;
        var n = Math.Min(prices.Length, discounts.Length);

        Array.Sort(prices, (a, b) => b - a);
        Array.Sort(discounts, (a, b) => b - a);

        for (var i = 0; i < n; i++)
        {
            double p = prices[i];
            double d = discounts[i];
            result += (p * (100 - d)) / 100;
        }

        for (var j = n; j < prices.Length; j++)
        {
            result += prices[j];
        }

        return result;
    }
}