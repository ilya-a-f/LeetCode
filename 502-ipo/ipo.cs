public class Solution
{
    public int FindMaximizedCapital(int k, int w, int[] profits, int[] capital)
    {
        Array.Sort(capital, profits);

        var i = 0;
        var result = w;
        var queue = new PriorityQueue<int, int>();

        while (k --> 0)
        {
            while (i < capital.Length && capital[i] <= result)
                queue.Enqueue(profits[i], -profits[i++]);

            if (queue.TryDequeue(out var profit, out _))
                result += profit;
            else
                break;
        }

        return result;
    }
}