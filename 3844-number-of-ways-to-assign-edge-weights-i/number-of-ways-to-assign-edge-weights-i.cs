public class Solution
{
    public int AssignEdgeWeights(int[][] edges)
    {
        var mod = 1_000_000_007;
        var n = edges.Length + 1;
        var adj = BuildAdjacencyArr(n, edges);
        var maxDepth = GetMaxDepth(n, adj, root: 1);
        return AssignWeightsDP(maxDepth, mod);

        static List<int>[] BuildAdjacencyArr(int n, int[][] edges)
        {
            var arr = new List<int>[n + 1];

            for (var i = 1; i <= n; i++)
                arr[i] = new();

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                arr[u].Add(v);
                arr[v].Add(u);
            }

            return arr;
        }

        static int GetMaxDepth(int n, List<int>[] adj, int root)
        {
            var maxDepth = 0;
            var visited = new BitArray(n + 1);
            var stack = new Stack<(int, int)>();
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

        static int AssignWeightsDP(int maxDepth, int mod)
        {
            var curr = 1;
            var result = 1;

            for (var i = 1; i < maxDepth; i++)
            {
                result += curr;
                result %= mod;
                curr <<= 1;
                curr %= mod;
            }

            return result;
        }
    }
}