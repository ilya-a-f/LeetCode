public class Solution
{
    public long PickGifts(int[] gifts, int k)
    {
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(gifts.Select(g => (g, -g)));

        foreach (var i in Enumerable.Range(1, k))
        {
            var left = (int)Math.Sqrt(queue.Dequeue());
            queue.Enqueue(left, -left);
        }

        return queue.UnorderedItems.Sum(t => (long)t.Element);
    }
}