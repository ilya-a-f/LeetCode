public class Solution
{
    public long[] MinCost(int n, int[][] roads, int[] appleCost, int k)
    {
        var adj = BuildAdjacencyArr();
        var queue = new PriorityQueue<int, long>();
        var result = new long[n];

        for (var i = 0; i < n; i++)
        {
            result[i] = appleCost[i];
            queue.Enqueue(i, appleCost[i]);
        }

        while (queue.TryDequeue(out var from, out var totalCost))
        {
            if (totalCost > result[from])
                continue;

            foreach (var (to, cost) in adj[from])
            {
                var newCost = totalCost + (k + 1) * cost;

                if (result[to] > newCost)
                {
                    result[to] = newCost;
                    queue.Enqueue(to, newCost);
                }
            }
        }

        return result;

        List<(int, int)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            foreach (var road in roads)
            {
                var cost = road[2];
                var a = road[0] - 1;
                var b = road[1] - 1;
                arr[a].Add((b, cost));
                arr[b].Add((a, cost));
            }

            return arr;
        }
    }
}