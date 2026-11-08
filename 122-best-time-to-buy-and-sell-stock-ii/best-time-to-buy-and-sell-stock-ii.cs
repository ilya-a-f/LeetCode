public class Solution
{
    public int MaxProfit(int[] prices)
    {
        var maxProfit = 0;

        for (var i = 1; i < prices.Length; i++)
        {
            var profit = prices[i] - prices[i - 1];
            maxProfit += Math.Max(0, profit);
        }

        return maxProfit;
    }
}