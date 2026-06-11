public class Solution
{
    public int AssignEdgeWeights(int[][] edges)
    {
        var n = edges.Length + 1;
        var adj = BuildAdjacencyArr();
        var maxDepth = GetMaxDepth();
        var num = new BigInteger(maxDepth);
        return (int)BigInteger.ModPow(2, maxDepth - 1, 1_000_000_007);

        int Pow(int x, int y, int mod)
        {
            var result = 1L;
            var baseVal = 1L * x;

            while (y > 0)
            {
                if ((y & 1) == 1)
                {
                    result *= baseVal;
                    result %= mod;
                }

                baseVal *= baseVal;
                baseVal %= mod;
                y >>= 1;
            }

            return (int)result;
        }

        int GetMaxDepth()
        {
            var maxDepth = 0;
            var visited = new BitArray(n + 1);
            var stack = new Stack<(int, int)>();
            stack.Push((1, 0));

            while (stack.Count > 0)
            {
                var (curr, depth) = stack.Pop();
                maxDepth = Math.Max(depth, maxDepth);
                visited[curr] = true;

                foreach (var child in adj[curr])
                {
                    if (!visited[child])
                        stack.Push((child, depth + 1));
                }
            }

            return maxDepth;
        }

        List<int>[] BuildAdjacencyArr()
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
    }
}