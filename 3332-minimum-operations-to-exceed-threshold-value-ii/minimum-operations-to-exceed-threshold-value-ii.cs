public class Solution
{
    public int MinOperations(int[] nums, int k)
    {
        var result = 0;
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(nums.Select(n => (n, n)));

        while (queue.TryDequeue(out var x, out _) && x < k)
        {
            result += 1;

            if (queue.TryDequeue(out var y, out _) && y < k)
            {
                var n = 1L * Math.Min(x, y) * 2 + Math.Max(x, y);
                if (n < k)
                    queue.Enqueue((int)n, (int)n);
            }
        }

        return result;
    }
}