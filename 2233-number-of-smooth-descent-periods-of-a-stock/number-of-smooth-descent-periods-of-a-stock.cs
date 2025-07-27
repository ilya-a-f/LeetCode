public class Solution
{
    public long GetDescentPeriods(int[] prices)
    {
        long result = prices.Length;

        for (var start = 0; start < prices.Length; start++)
        {
            var end = start;

            while (end + 1 < prices.Length && prices[end] - prices[end + 1] == 1)
            {
                result += end - start + 1;
                end += 1;
            }

            start = end;
        }

        return result;        
    }
}