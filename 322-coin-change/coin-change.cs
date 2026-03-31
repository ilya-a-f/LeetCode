public class Solution
{
    public int CoinChange(int[] coins, int amount)
    {
        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(0);
        visited.Add(0);

        for (var number = 0; queue.Count > 0; number++)
        for (var count = queue.Count; count > 0; count--)
        {
            var current = queue.Dequeue();
            if (current == amount)
                return number;

            foreach (var coin in coins)
            {
                if (current + coin <= amount &&
                    visited.Add(current + coin))
                    queue.Enqueue((current + coin));
            }
        }

        return -1;
    }
}