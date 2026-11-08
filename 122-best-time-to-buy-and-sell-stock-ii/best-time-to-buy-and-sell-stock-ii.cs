public class Solution
{
    public int MaxProfit(int[] prices)
    {
        var result = 0;
        var buyPrice = prices[0];

        for (var i = 1; i < prices.Length; i++)
        {
            if (prices[i] < prices[i - 1])
            {
                result += Math.Max(0, prices[i - 1] - buyPrice);
                buyPrice = prices[i];
            }
        }

        result += prices[^1] - buyPrice;
        return result;
    }
}