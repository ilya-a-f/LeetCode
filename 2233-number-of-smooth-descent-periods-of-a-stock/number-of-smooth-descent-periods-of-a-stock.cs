public class Solution
{
    public long GetDescentPeriods(int[] prices)
    {
        var start = 0;
        var result = 0L;

        while (start < prices.Length)
        {
            var len = 1;

            while (start + len < prices.Length &&
                prices[start] - prices[start + len] == len)
                len++;

            result += 1L * len * (len + 1) / 2;
            start += len;
        }

        return result;
    }
}