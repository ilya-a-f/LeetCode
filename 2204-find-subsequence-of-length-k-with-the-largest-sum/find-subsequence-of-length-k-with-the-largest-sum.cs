public class Solution
{
    public int[] MaxSubsequence(int[] nums, int k)
    {
        var queue = new PriorityQueue<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            queue.Enqueue(i, nums[i]);
            if (queue.Count > k)
                queue.Dequeue();
        }

        var items = queue.UnorderedItems.ToArray();
        Array.Sort(items, (a, b) => a.Element.CompareTo(b.Element));
        return Array.ConvertAll(items, p => p.Priority);
    }
}