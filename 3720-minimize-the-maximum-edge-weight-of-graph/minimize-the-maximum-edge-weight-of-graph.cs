public class Solution
{
    public int MinMaxWeight(int n, int[][] edges, int threshold)
    {
        var adj = BuildAdjacencyInversed();
        var queue = new PriorityQueue<int, int>();
        var visited = new bool[n];
        var reachable = 0;
        var result = 0;

        queue.Enqueue(0, 0);

        while (queue.TryDequeue(out var curr, out var currWeight))
        {
            if (visited[curr])
                continue;

            visited[curr] = true;
            result = Math.Max(result, currWeight);

            if (++reachable == n)
                return result;

            foreach (var (next, weight) in adj[curr])
            {
                if (!visited[next])
                    queue.Enqueue(next, weight);
            }
        }

        return -1;

        List<(int, int)>[] BuildAdjacencyInversed()
        {
            var arr = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                var w = edge[2];
                arr[b].Add((a, w));
            }

            return arr;
        }
    }
}