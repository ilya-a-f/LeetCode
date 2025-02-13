public class Solution
{
    public int MinOperations(int[] nums, int k)
    {
        var operations = 0;
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(nums.Select(num => (num, num)));

        while (queue.TryDequeue(out var x, out _) && x < k)
        {
            operations += 1;

            if (queue.TryDequeue(out var y, out _) && 2 * x < k - y)
                queue.Enqueue(2 * x + y, 2 * x + y);
        }

        return operations;
    }
}