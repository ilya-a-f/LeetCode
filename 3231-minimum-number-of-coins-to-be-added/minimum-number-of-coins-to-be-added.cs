public class Solution
{
    public int MinimumAddedCoins(int[] coins, int target)
    {
        var added = 0;
        var obtainable = 0;
        var items = coins.Select(c => (c, c));
        var queue = new PriorityQueue<int, int>(items);

        while (obtainable < target)
        {
            var x = obtainable + 1;

            if (queue.TryPeek(out var coin, out _) && coin <= x)
            {
                obtainable += coin;
                queue.Dequeue();
            }
            else
            {
                obtainable += x;
                added += 1;
            }
        }

        return added;
    }
}