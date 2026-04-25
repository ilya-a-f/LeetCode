public class Solution
{
    public int EvenSumSubgraphs(int[] nums, int[][] edges)
    {
        var result = 0;
        var n = nums.Length;
        var adj = BuildAdjacencyList();

        for (var i = 1; i < 1 << n; i++)
            result += IsEven(i) && IsConnected(i) ? 1 : 0;

        return result;

        List<int>[] BuildAdjacencyList()
        {
            var adj = new List<int>[n];

            for (var i = 0; i < n; i++)
                adj[i] = new List<int>();

            foreach (var edge in edges)
            {
                adj[edge[0]].Add(edge[1]);
                adj[edge[1]].Add(edge[0]);
            }

            return adj;
        }

        bool IsConnected(int mask)
        {
            var nodes = 0;
            var root = int.TrailingZeroCount(mask);
            var visited = new bool[n];
            visited[root] = true;
            Dfs(root);
            return nodes == int.PopCount(mask);

            void Dfs(int node)
            {
                nodes += 1;

                foreach (var next in adj[node])
                {
                    if ((mask & (1 << next)) != 0 && !visited[next])
                    {
                        visited[next] = true;
                        Dfs(next);
                    }                    
                }
            }
        }

        bool IsEven(int mask)
        {
            var sum = 0;

            for (var i = 0; i < n; i++)
            {
                if ((mask & (1 << i)) != 0)
                    sum += nums[i];
            }

            return int.IsEvenInteger(sum);
        }
    }
}