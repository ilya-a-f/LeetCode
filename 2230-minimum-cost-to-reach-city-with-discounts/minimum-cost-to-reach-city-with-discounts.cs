public class Solution
{
    public int MinimumCost(int n, int[][] highways, int discounts)
    {
        discounts = Math.Min(discounts, highways.Length);
        discounts = Math.Min(discounts, n - 1);

        var queue = new PriorityQueue<(int, int), int>();
        var costs = BuildCostsMatrix(n, discounts);
        var adj = BuildAdjacencyArr(n, highways);
        queue.Enqueue((0, discounts), 0);

        for (var d = 0; d < discounts; d++)
            costs[0, d] = 0;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            var (currCity, currDiscounts) = curr;

            if (currCity == n - 1)
                return currCost;

            if (costs[currCity, currDiscounts] < currCost)
                continue;

            foreach (var (nextCity, toll) in adj[currCity])
            {
                TryEnqueue(nextCity, currDiscounts, currCost + toll);
                TryEnqueue(nextCity, currDiscounts - 1, currCost + toll / 2);
            }
        }

        return -1;

        void TryEnqueue(int nextCity, int nextDiscounts, int nextCost)
        {
            if (nextDiscounts >= 0 && costs[nextCity, nextDiscounts] > nextCost)
            {
                queue.Enqueue((nextCity, nextDiscounts), nextCost);
                costs[nextCity, nextDiscounts] = nextCost;
            }
        }

        static List<(int, int)>[] BuildAdjacencyArr(int n, int[][] highways)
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

        static int[,] BuildCostsMatrix(int n, int discounts)
        {
            var costs = new int[n, discounts + 1];

            for (var i = 0; i < n; i++)
            for (var d = 0; d <= discounts; d++)
            {
                costs[i, d] = int.MaxValue;
            }

            return costs;
        }
    }
}