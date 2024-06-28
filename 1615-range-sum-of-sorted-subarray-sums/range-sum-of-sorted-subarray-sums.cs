public class Solution
{
    public int RangeSum(int[] nums, int n, int left, int right)
    {
        var queue = new PriorityQueue<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            queue.Enqueue(element: i, priority: nums[i]);
        }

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