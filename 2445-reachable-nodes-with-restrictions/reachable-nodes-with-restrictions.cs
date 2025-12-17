public class Solution
{
    public int ReachableNodes(int n, int[][] edges, int[] restricted)
    {
        var list = GetAdjacencyList();
        var set = restricted.ToHashSet();
        return Dfs(0, int.MinValue);

        int Dfs(int node, int parent)
        {
            if (set.Contains(node))
                return 0;

            var reachable = 1;

            foreach (var child in list[node])
            {
                if (child != parent)
                    reachable += Dfs(child, node);
            }

            return reachable;
        }

        List<List<int>> GetAdjacencyList()
        {
            var list = new List<List<int>>(n);

            for (var i = 0; i < n; i++)
            {
                list.Add(new List<int>());
            }

            foreach (var edge in edges)
            {
                list[edge[0]].Add(edge[1]);
                list[edge[1]].Add(edge[0]);
            }

            return list;
        }
    }
}