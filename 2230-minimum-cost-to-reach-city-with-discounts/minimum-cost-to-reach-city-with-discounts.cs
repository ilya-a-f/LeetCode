public class Solution
{
    public int MinimumCost(int n, int[][] highways, int discounts)
    {
        var adj = BuildAdjacencyArr();
        var queue = new PriorityQueue<(int, int), int>();
        queue.Enqueue((0, discounts), 0);
        var costs = new int[n][];

        for (var i = 0; i < n; i++)
        {
            costs[i] = new int[discounts + 1];
            Array.Fill(costs[i], int.MaxValue);
        }

        costs[0][discounts] = 0;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            var (currCity, currDiscounts) = curr;

            //if (currCity == n - 1)
              //  return currCost;

            if (costs[currCity][currDiscounts] < currCost)
                continue;
            
            foreach (var (nextCity, toll) in adj[currCity])
            {
                TryEnqueue(nextCity, currDiscounts, currCost + toll);
                TryEnqueue(nextCity, currDiscounts - 1, currCost + toll / 2);
            }
        }

        var result = costs[n - 1].Min();
        return result != int.MaxValue ? result : -1;

        void TryEnqueue(int nextCity, int discounts, int nextCost)
        {
            if (discounts < 0)
                return;

            if (costs[nextCity][discounts] > nextCost)
            {
                costs[nextCity][discounts] = nextCost;
                queue.Enqueue((nextCity, discounts), nextCost);
            }
        }

        List<(int, int)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();
            
            foreach (var highway in highways)
            {
                var city1 = highway[0];
                var city2 = highway[1];
                var toll  = highway[2];
                arr[city1].Add((city2, toll));
                arr[city2].Add((city1, toll));
            }

            return arr;
        }
    }
}