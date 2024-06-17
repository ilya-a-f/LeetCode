public class Solution
{
    public int MinimumAddedCoins(int[] coins, int target)
    {
        var added = 0;
        var obtainable = 0;
        var queue = new Queue<int>(coins.Order());

        while (obtainable < target)
        {
            var x = obtainable + 1;

            if (queue.TryPeek(out var coin) && coin <= x)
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