public class Solution
{
    public int TreeDiameter(int[][] edges)
    {
        var maxDiameter = 0;
        var list = GetAdjacencyList(edges);
        MaxHeight(0, int.MinValue);
        return maxDiameter;

        int MaxHeight(int node, int parent)
        {
            var maxHeight1 = 0;
            var maxHeight2 = 0;

            foreach (var child in list[node])
            {
                if (child == parent)
                    continue;

                var height = MaxHeight(child, node);
                maxHeight2 = Math.Max(maxHeight2, Math.Min(maxHeight1, height));
                maxHeight1 = Math.Max(maxHeight1, height);
            }

            maxDiameter = Math.Max(maxHeight1 + maxHeight2, maxDiameter);
            return maxHeight1 + 1;
        }

        List<List<int>> GetAdjacencyList(int[][] edges)
        {
            var n = edges.Length + 1;
            var list = new List<List<int>>(n);

            for (var i = 0; i < n; i++)
                list.Add(new());

            foreach (var edge in edges)
            {
                list[edge[0]] ??= new();
                list[edge[1]] ??= new();
                list[edge[0]].Add(edge[1]);
                list[edge[1]].Add(edge[0]);
            }

            return list;
        }
    }
}