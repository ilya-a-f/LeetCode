public class Solution
{
    public long PickGifts(int[] gifts, int k)
    {
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(gifts.Select(gift => (gift, -gift)));

        foreach (var i in Enumerable.Range(1, k))
        {
            var left = (int)Math.Sqrt(queue.Dequeue());
            queue.Enqueue(left, -left);
        }

        return queue.UnorderedItems
            .Aggregate(0L, (sum, kv) => sum + kv.Element);
    }
}