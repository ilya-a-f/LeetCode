public class Solution
{
    public int MaxProfit(int[] prices)
    {
        var result = 0;

        for (var i = 1; i < prices.Length; i++)
        {
            var diff = prices[i] - prices[i - 1];
            result += Math.Max(0, diff);
        }

        return result;
    }
}