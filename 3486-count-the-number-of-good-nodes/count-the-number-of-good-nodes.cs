public class Solution
{
    public int CountGoodNodes(int[][] edges)
    {
        var result = 0;
        var adj = BuildAdjacencyList();
        Dfs(root: 0, parent: -1);
        return result;

        int Dfs(int root, int parent)
        {
            var count = 1;

            var sizes = adj[root]
                .Where(child => child != parent)
                .Select(child =>
                {
                    var size = Dfs(child, root);
                    count += size;
                    return size;
                })
                .ToList();

            if (sizes.All(size => sizes[0] == size))
                result += 1;

            return count;
        }

        List<int>[] BuildAdjacencyList()
        {
            var n = edges.Length + 1;
            var adj = new List<int>[n];

            for (var i = 0; i < n; i++)
                adj[i] = new();

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                adj[a].Add(b);
                adj[b].Add(a);
            }

            return adj;
        }
    }
}