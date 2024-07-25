public class Solution
{
    public int[] SortArray(int[] nums)
    {
        var result = new int[nums.Length];
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(nums.Select(num => (num, num)));

        for (var i = 0; i < nums.Length; i++)
            result[i] = queue.Dequeue();

        return result;
    }
}