public class Solution
{
    public long PickGifts(int[] gifts, int k)
    {
        var comparer = Comparer<int>.Create((x, y) => y - x);
        var queue = new PriorityQueue<int, int>(comparer);

        foreach (var gift in gifts)
        {
            queue.Enqueue(gift, gift);
        }

        for (var i = 1; i <= k; i++)
        {
            var gift = queue.Dequeue();
            var sqrt = Math.Sqrt(gift);
            var left = (int)sqrt;
            queue.Enqueue(left, left);
        }

        return queue.UnorderedItems
            .Aggregate(0L, (sum, kv) => sum + kv.Element);
    }
}