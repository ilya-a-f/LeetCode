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
            var odd = 1;
            var even = 0;
            var result = 1;
            const int mod = 1_000_000_007;

            for (var i = 2; i <= len; i++)
            {
                var newOdd = 0;
                var newEven = 0;

                if (int.IsOddInteger(i))
                {
                    newEven = (even + odd) % mod;
                    newOdd = (even + odd) % mod;
                }

                if (int.IsEvenInteger(i))
                {
                    newEven = (even + odd) % mod;
                    newOdd = (even + odd) % mod;
                }

                result += newOdd;
                result %= 1_000_000_007;

                //Console.WriteLine($"i={i} odd={odd} even={even} newOdd={newOdd} newEven={newEven} result={result}");

                (odd, even) = (newOdd, newEven);
            }

            return result;
        }

        
        return (int)BigInteger.ModPow(2, maxDepth - 1, 1_000_000_007);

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