public class Solution
{
    public long GetDescentPeriods(int[] prices)
    {
        long result = prices.Length;

        for (var start = 0; start < prices.Length; start++)
        {
            var end = start + 1;
            //Console.WriteLine($"start={start} end={end}");

            for (; end < prices.Length; end++)
            {
                if (prices[start] - prices[end] == end - start)
                {
                    result += end - start;
                    //Console.WriteLine(string.Join(",", prices[start..(end + 1)]));
                }
                else
                {
                    end -= 1;
                    break;
                }
            }
            
            start = end;
        }

        return result;        
    }
}