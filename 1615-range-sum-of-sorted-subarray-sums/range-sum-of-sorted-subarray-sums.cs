public class Solution
{
    public int RangeSum(int[] nums, int n, int left, int right)
    {
        var queue = new PriorityQueue<int, int>();
        var items = Enumerable.Range(0, nums.Length).Select(i => (i, nums[i]));
        queue.EnqueueRange(items);
        var result = 0L;

        for (var j = 1; j <= right; j++)
        {
            queue.TryDequeue(out var i, out var sum);

            if (i --> 0)
                queue.Enqueue(element: i, priority: sum + nums[i]);

            if (j >= left)
                result += sum;
        }

        return (int)(result % 1_000_000_007);
    }
}