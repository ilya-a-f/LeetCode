public class Solution
{
    public long GetDescentPeriods(int[] prices)
    {
        var result = 0L;

        for (int beg = 0, end = 0; beg < prices.Length; beg = end)
        {
            while (end < prices.Length &&
                prices[beg] - prices[end] == end - beg)
                end++;

            var len = end - beg;
            result += 1L * len * (len + 1) / 2;
        }

        return result;
    }
}