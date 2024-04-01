public class Solution
{
    public long PickGifts(int[] gifts, int k)
    {
        var defaultc = Comparer<int>.Default;
        var comparer = Comparer<int>.Create((x, y) => -1 * defaultc.Compare(x, y));
        var queue = new PriorityQueue<int, int>(comparer);

        foreach (var gift in gifts)
        {
            queue.Enqueue(gift, gift);
        }

        for (var i = 1; i <= k; i++)
        {
            var gift = queue.Dequeue();
            var left = (int)Math.Sqrt(gift);
            queue.Enqueue(left, left);
        }

        var result = queue.UnorderedItems
            .Aggregate(0L, (sum, kv) => sum + kv.Element);

        return result;
    }
}