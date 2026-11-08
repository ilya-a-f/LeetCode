public class Solution
{
    public int MaxProfit(int[] prices)
    {
        var result = 0;
        var prev = prices[0];

        for (var i = 1; i < prices.Length; i++)
        {
            if (prices[i] < prices[i - 1])
            {
                result += Math.Max(0, prices[i - 1] - prev);
                prev = prices[i];
            }
        }

        result += prices[^1] - prev;
        return result;
    }
}