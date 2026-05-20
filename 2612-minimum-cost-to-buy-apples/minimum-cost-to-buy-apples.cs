public class Solution
{
    public long[] MinCost(int n, int[][] roads, int[] appleCost, int k)
    {
        var result = new long[n];
        var adj = BuildAdjacencyArr();
        var queue = new PriorityQueue<int, long>();

        for (var i = 0; i < n; i++)
        {
            result[i] = appleCost[i];
            queue.Enqueue(i, appleCost[i]);
        }

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            if (currCost > result[curr])
                continue;

            foreach (var (next, cost) in adj[curr])
            {
                var nextCost = currCost + (k + 1) * cost;

                if (result[next] > nextCost)
                {
                    queue.Enqueue(next, nextCost);
                    result[next] = nextCost;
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