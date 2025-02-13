public class Solution
{
    public int MinOperations(int[] nums, int k)
    {
        var queue = new PriorityQueue<long, long>();
        queue.EnqueueRange(nums.Select(n => ((long)n, (long)n)));
        var result = 0;

        while (queue.TryPeek(out var peek, out _) && peek < k)
        {
            result += 1;
            var x = queue.Dequeue();
            var y = queue.Dequeue();
            var n = Math.Min(x, y) * 2 + Math.Max(x, y);
            queue.Enqueue(n, n);
        }

        return result;                
    }
}