public class Solution
{
    public int LargestSumAfterKNegations(int[] nums, int k)
    {
        var items = nums.Select(num => (num, num));
        var queue = new PriorityQueue<int, int>(items);

        for (var i = 0; i < k; i++)
        {
            var num = queue.Dequeue();
            queue.Enqueue(-num, -num);
        }

        return queue.UnorderedItems.Sum(kv => kv.Item1);
    }
}