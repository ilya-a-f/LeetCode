public class Solution
{
    public long PickGifts(int[] gifts, int k)
    {
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(gifts.Select(gift => (gift, -gift)));

        Enumerable.Range(1, k).Aggregate(queue, (queue, i) =>
        {
            var gift = queue.Dequeue();
            var left = (int)Math.Sqrt(gift);
            queue.Enqueue(left, -left);
            return queue;
        });

        return queue.UnorderedItems
            .Aggregate(0L, (sum, kv) => sum + kv.Element);
    }
}