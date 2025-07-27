public class Solution
{
    public long GetDescentPeriods(int[] prices)
    {
        var result = 0L;

        for (int beg = 0, end = 0; beg < prices.Length; beg = end)
        {
            while (end < prices.Length && prices[beg] + beg == prices[end] + end)
                result += ++end - beg;
        }

        return result;
    }
}