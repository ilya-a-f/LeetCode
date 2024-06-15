public class Solution
{
    public int FindMaximizedCapital(int k, int w, int[] profits, int[] capital)
    {
        Array.Sort(capital, profits);

        var i = 0;
        var queue = new PriorityQueue<int, int>();

        while (k --> 0)
        {
            for (; i < capital.Length && capital[i] <= w; i++)
                queue.Enqueue(profits[i], -profits[i]);

            if (!queue.TryDequeue(out var profit, out _))
                break;

            w += profit;
        }

        return w;
    }
}