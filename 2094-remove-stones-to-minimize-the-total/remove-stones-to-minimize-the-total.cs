public class Solution
{
    public int MinStoneSum(int[] piles, int k)
    {
        var n = piles.Length;
        var comparer = Comparer<int>.Create((a, b) => piles[b] - piles[a]);
        var queue = new PriorityQueue<int, int>(comparer);
        var items = Enumerable.Range(0, n).Select(i => (i, i));
        queue.EnqueueRange(items);

        while (k --> 0 && queue.TryDequeue(out var i, out _) && piles[i] != 1)
        {
            piles[i] -= piles[i] / 2;
            queue.Enqueue(i, i);
        }

        return piles.Sum();
    }
}