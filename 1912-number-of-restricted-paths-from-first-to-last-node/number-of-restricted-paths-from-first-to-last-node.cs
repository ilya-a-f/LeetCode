public class Solution
{
    public int CountRestrictedPaths(int n, int[][] edges)
    {
        var adj = BuildAdjacencyArr(n, edges);
        var distances = CalculateDistances(n, adj);
        return CountRestrictedPaths(n, adj, distances);
    }

    public int CountRestrictedPaths(
        int n, List<(int, int)>[] adj, long[] distances)
    {
        var count = new int[n + 1];
        var nodes = new int[n + 1];
        count[1] = 1;

        for (var i = 1; i <= n; i++)
            nodes[i] = i;

        Array.Sort(nodes, (a, b) =>
            distances[b].CompareTo(distances[a]));

        foreach (var curr in nodes)
        foreach (var (next, _) in adj[curr])
        {
            if (distances[curr] > distances[next])
            {
                count[next] += count[curr];
                count[next] %= 1_000_000_007;
            }
        }

        return count[n];
    }

    long[] CalculateDistances(int n, List<(int, int)>[] adj)
    {
        var distances = new long[n + 1];
        var queue = new PriorityQueue<int, long>();

        Array.Fill(distances, long.MaxValue);
        queue.Enqueue(n, 0);
        distances[n] = 0;

        while (queue.TryDequeue(out var curr, out var currDist))
        {
            if (distances[curr] < currDist)
                continue;

            foreach (var (next, weight) in adj[curr])
            {
                var nextDist = currDist + weight;

                if (distances[next] > nextDist)
                {
                    distances[next] = nextDist;
                    queue.Enqueue(next, nextDist);
                }
            }
        }

        return distances;
    }

    List<(int, int)>[] BuildAdjacencyArr(int n, int[][] edges)
    {
        var arr = new List<(int, int)>[n + 1];

        for (var i = 0; i <= n; i++)
            arr[i] = new();

        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            var weight = edge[2];
            arr[u].Add((v, weight));
            arr[v].Add((u, weight));
        }

        return arr;
    }
}