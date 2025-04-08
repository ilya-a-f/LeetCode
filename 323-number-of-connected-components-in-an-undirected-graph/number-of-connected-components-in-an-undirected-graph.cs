public class Solution
{
    public int CountComponents(int n, int[][] edges)
    {
        var dict = new Dictionary<int, List<int>>();
        var nodes = new HashSet<int>();

        for (var i = 0; i < n; i++)
        {
            dict[i] = new();
            nodes.Add(i);
        }

        foreach (var edge in edges)
        {
            dict[edge[0]].Add(edge[1]);
            dict[edge[1]].Add(edge[0]);
        }

        var result = 0;

        while (nodes.Any())
        {
            result += 1;
            var node = nodes.First();
            Dfs(node, int.MinValue);
        }

        return result;

        void Dfs(int node, int parent)
        {
            nodes.Remove(node);

            foreach (var next in dict[node])
            {
                if (next != parent && nodes.Contains(next))
                    Dfs(next, node);
            }
        }
    }
}