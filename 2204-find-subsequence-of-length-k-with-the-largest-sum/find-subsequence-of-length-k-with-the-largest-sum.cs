public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var queue = new PriorityQueue<int, int>();
        foreach (var num in nums)
            queue.Enqueue(num, num);

        var list = nums.ToList();
        while (queue.Count > k)
            list.Remove(queue.Dequeue());

        return list.ToArray();
    }
}