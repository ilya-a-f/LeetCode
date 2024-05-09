public class Solution
{
    public long MaximumHappinessSum(int[] happiness, int k)
    {
        var result = 0L;
        var queue = new PriorityQueue<int, int>();

        foreach (var h in happiness)
        {
            queue.Enqueue(h, h);

            if (queue.Count > k)
                queue.Dequeue();
        }

        for (var i = k - 1; i >= 0; i--)
            result += Math.Max(queue.Dequeue() - i, 0L);

        return result;
    }
}