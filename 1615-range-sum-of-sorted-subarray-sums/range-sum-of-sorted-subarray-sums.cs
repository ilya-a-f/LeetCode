public class Solution
{
    public int RangeSum(int[] nums, int n, int left, int right)
    {
        var queue = new PriorityQueue<int, int>();
        var items = nums.Select((num, i) => (i, num));
        queue.EnqueueRange(items);
        var result = 0L;

        for (var j = 1; j <= right; j++)
        {
            queue.TryDequeue(out var i, out var num);

            if (i --> 0)
                queue.Enqueue(element: i, priority: num + nums[i]);

            if (j >= left)
                result += num;
        }

        return (int)(result % 1_000_000_007);
    }
}