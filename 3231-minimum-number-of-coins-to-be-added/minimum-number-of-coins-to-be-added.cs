public class Solution
{
    public int MinimumAddedCoins(int[] coins, int target)
    {
        var result = 0;
        var obtainable = 0;
        var queue = new PriorityQueue<int, int>();

        foreach (var coin in coins)
            queue.Enqueue(coin, coin);

        while (obtainable < target)
        {
            if (queue.TryPeek(out var peek, out _) && peek <= obtainable + 1)
            {
                obtainable += queue.Dequeue();
            }
            else
            {
                obtainable += obtainable + 1;
                result += 1;
            }
        }

        return result;
    }
}