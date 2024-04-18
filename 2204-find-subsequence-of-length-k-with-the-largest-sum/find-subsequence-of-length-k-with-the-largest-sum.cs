public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var queue = new PriorityQueue<int , int>();

        for (var i = 0; i < nums.Length; i++)
        {
            queue.Enqueue(i, nums[i]);
            if (queue.Count > k)
                queue.Dequeue();
        }

        return queue.UnorderedItems.OrderBy(p => p.Element).Select(p => p.Priority).ToArray();
    }
    /*
        .Select((num, index) => (num, index))
        .OrderByDescending(t => t.num)
        .Take(k)
        .OrderBy(t => t.index)
        .Select(t => t.num)
        .ToArray();
        */
}