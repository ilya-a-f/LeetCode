public class Solution
{
    public int MinStoneSum(int[] piles, int k)
    {
        var comparer = Comparer<int>.Create((a, b) => piles[b] - piles[a]);
        var queue = new PriorityQueue<int, int>(comparer);

        for (var i = 0; i < piles.Length; i++)
            queue.Enqueue(piles[i], i);

        while (k --> 0 && queue.TryDequeue(out _, out var i))
        {
            if (piles[i] == 1)
                break;

            piles[i] -= piles[i] / 2;
            queue.Enqueue(piles[i], i);
        }

        return piles.Sum();
    }
}