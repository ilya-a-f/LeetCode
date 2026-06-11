public class Solution
{
    const int RootId = 1;
    const int Mod = 1_000_000_007;

    public int AssignEdgeWeights(int[][] edges)
    {
        var n = edges.Length + 1;
        var adj = BuildAdjacencyArr(n, edges);
        var maxDepth = GetMaxDepth(n, adj, RootId);
        return (int)BigInteger.ModPow(2, maxDepth - 1, Mod);
    }

    public int[][] BuildAdjacencyArr(int n, int[][] edges)
    {
        var arr = new int[n + 1][];
        var degree = new int[n + 1];

        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            degree[u] += 1;
            degree[v] += 1;
        }

        for (var i = 1; i <= n; i++)
            arr[i] = new int[degree[i]];

        Array.Clear(degree);

        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            arr[u][degree[u]++] = v;
            arr[v][degree[v]++] = u;
        }

        return arr;
    }

    public int GetMaxDepth(int n, int[][] adj, int root)
    {
        var depths = new int[n + 1];
        var visited = new BitArray(n + 1);
        var stack = new Stack<int>();
        stack.Push(root);

        while (stack.TryPop(out var curr))
        {
            visited[curr] = true;
            var depth = depths[curr];

            foreach (var next in adj[curr])
            {
                if (!visited[next])
                {
                    depths[next] = depth + 1;
                    stack.Push(next);
                }
            }
        }

        return depths.Max();
    }
}