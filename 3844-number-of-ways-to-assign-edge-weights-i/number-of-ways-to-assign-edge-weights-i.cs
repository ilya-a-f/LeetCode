public class Solution
{
    public int AssignEdgeWeights(int[][] edges)
    {
        var n = edges.Length + 1;
        var adj = BuildAdjacencyArr();
        var maxDepth = GetMaxDepth();
        return AssignWeights(maxDepth);

        int AssignWeights(int len)
        {
            if (len == 0)
                return 0;
            
            if (len == 1)
                return 1;
            
            if (len == 2)
                return 2;

            var val = 1;
            var result = 2;
            const int mod = 1_000_000_007;

            for (var i = 3; i <= len; i++)
            {
                val = 2 * val % mod; 
                result += val;
                result %= 1_000_000_007;
                
            }

            return result;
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