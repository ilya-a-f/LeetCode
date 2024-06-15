public class Solution
{
    public int FindMaximizedCapital(int k, int w, int[] profits, int[] capital)
    {
        Array.Sort(capital, profits);

        //Console.WriteLine(string.Join(",", profits));
        //Console.WriteLine(string.Join(",", capital));

        var queue = new PriorityQueue<int, int>();
        var result = w;
        var i = 0;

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