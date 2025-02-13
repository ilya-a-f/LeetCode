public class Solution
{
    public int MinOperations(int[] nums, int k)
    {
        var operations = 0;
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(nums.Select(n => (n, n)));

        while (queue.TryDequeue(out var x, out _) && x < k)
        {
            operations += 1;

            if (queue.TryDequeue(out var y, out _) && x * 2 < k - y)
                queue.Enqueue(2 * x + y, 2 * x + y);
        }

        return operations;
    }
}