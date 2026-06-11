public class Solution
{
    const int RootId = 1;
    const int Mod = 1_000_000_007;

    public int AssignEdgeWeights(int[][] edges)
    {
        var adj = BuildAdjacencyArr(edges);
        var maxDepth = GetMaxDepth(adj, RootId);
        return (int)BigInteger.ModPow(2, maxDepth - 1, Mod);
    }

    public int[][] BuildAdjacencyArr(int[][] edges)
    {
        var n = edges.Length + 1;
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

    public int GetMaxDepth(int[][] adj, int root)
    {
        var maxDepth = 0;
        var stack = new Stack<(int, int)>();
        var visited = new BitArray(adj.Length);
        stack.Push((root, 0));

        while (stack.Count > 0)
        {
            var (curr, depth) = stack.Pop();
            maxDepth = Math.Max(depth, maxDepth);
            visited[curr] = true;

            foreach (var next in adj[curr])
            {
                if (!visited[next])
                    stack.Push((next, depth + 1));
            }
        }

        return maxDepth;
    }
}