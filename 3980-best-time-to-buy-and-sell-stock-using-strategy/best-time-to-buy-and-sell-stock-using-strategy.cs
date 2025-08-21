public class Solution
{
    public long MaxProfit(int[] prices, int[] strategy, int k)
    {
        var total = 0L;
        var extra = 0L;
        var maxExtra = 0L;

        for (var i = 0; i < prices.Length; i++)
        {
            extra += prices[i];
            extra -= prices[i] * strategy[i];
            total += prices[i] * strategy[i];

            if (i >= k / 2)
                extra -= prices[i - k / 2];

            if (i - k >= 0)
                extra += prices[i - k] * strategy[i - k];

            if (i >= k - 1)
                maxExtra = Math.Max(extra, maxExtra);
        }

        return total + maxExtra;
    }
}