public class Solution
{
    public int MinOperations(int[] nums, int k)
    {
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(nums.Select(n => (n, n)));
        var result = 0;

        while (queue.TryPeek(out var peek, out _) && peek < k)
        {
            result += 1;
            var x = queue.Dequeue();
            if (queue.TryDequeue(out var y, out _))
            {
                var n = 1L * Math.Min(x, y) * 2 + Math.Max(x, y);
                if (n < k)
                    queue.Enqueue((int)n, (int)n);
            }
        }

        return result;
    }
}