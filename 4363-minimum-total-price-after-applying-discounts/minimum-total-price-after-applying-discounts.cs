public class Solution
{
    public double MinPrice(int[] prices, int[] discounts)
    {
        double result = 0;
        var m = prices.Length;
        var n = discounts.Length;
        var min = Math.Min(m, n);

        Array.Sort(prices);
        Array.Reverse(prices);
        Array.Sort(discounts);
        Array.Reverse(discounts);

        for (var i = 0; i < min; i++)
        {
            double p = prices[i];
            double d = discounts[i];
            result += (p * (100 - d)) / 100;
        }

        for (var j = min; j < prices.Length; j++)
        {
            result += prices[j];
        }

        return result;
    }
}