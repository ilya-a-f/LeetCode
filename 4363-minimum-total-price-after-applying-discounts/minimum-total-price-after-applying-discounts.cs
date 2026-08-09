public class Solution
{
    public double MinPrice(int[] prices, int[] discounts)
    {
        double result = 0;
        var m = prices.Length;
        var n = discounts.Length;
        var min = Math.Min(m, n);

        // Use native ascending sort + reverse instead of a comparer delegate (avoids per-element delegate call overhead)
        Array.Sort(prices);
        Array.Reverse(prices);

        // discounts[j] is bounded in [1, 100] -> counting sort runs in O(n + 100) instead of O(n log n)
        var count = new int[101];
        foreach (var d in discounts)
        {
            count[d]++;
        }

        var sortedDiscounts = new int[n];
        var idx = 0;
        for (var val = 100; val >= 1; val--)
        {
            while (count[val] > 0)
            {
                sortedDiscounts[idx++] = val; // fill descending order directly from bucket counts
                count[val]--;
            }
        }

        for (var i = 0; i < min; i++)
        {
            double p = prices[i];
            double d = sortedDiscounts[i];
            result += (p * (100 - d)) / 100;
        }

        for (var j = min; j < prices.Length; j++)
        {
            result += prices[j];
        }

        return result;
    }
}