public class Solution
{
    public int ReachableNodes(int n, int[][] edges, int[] restricted)
    {
        var result = 0;
        var list = GetAdjacencyList();
        var set = restricted.ToHashSet();
        Dfs(0, int.MinValue);
        return result;

        void Dfs(int node, int parent)
        {
            if (set.Contains(node))
                return;
            
            result += 1;

            foreach (var child in list[node])
            {
                if (child == parent)
                    continue;
                
                Dfs(child, node);
            }
        }

        List<List<int>> GetAdjacencyList()
        {
            var n = edges.Length + 1;
            var list = new List<List<int>>();

            while (n --> 0)
            {
                list.Add(new());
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