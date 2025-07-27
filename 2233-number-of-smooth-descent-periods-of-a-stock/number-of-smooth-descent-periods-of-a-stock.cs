public class Solution
{
    public long GetDescentPeriods(int[] prices)
    {
        long result = 0;

        for (var start = 0; start < prices.Length; start++)
        {
            result += 1;
            var end = start;

            while (end + 1 < prices.Length && prices[end] - 1 == prices[end + 1])
                result += ++end - start + 1;

            start = end;
        }

        return result;
    }
}