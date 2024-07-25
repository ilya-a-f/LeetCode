public class Solution
{
    public int[] SortArray(int[] nums)
    {
        var items = nums.Select(num => (num, num));
        var queue = new PriorityQueue<int, int>(items);
        var result = new int[nums.Length];

        for (var i = 0; i < nums.Length; i++)
            result[i] = queue.Dequeue();

        return result;
    }
}