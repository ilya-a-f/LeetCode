public class Solution
{
    public int TreeDiameter(int[][] edges)
    {
        var maxDiameter = 0;
        var dict = GetAdjacencyDictionary(edges);
        MaxHeight(0, int.MinValue);
        return maxDiameter;

        int MaxHeight(int node, int parent)
        {
            var maxHeight1 = 0;
            var maxHeight2 = 0;

            foreach (var child in dict[node])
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

        Dictionary<int, List<int>> GetAdjacencyDictionary(int[][] edges)
        {
            var dict = new Dictionary<int, List<int>>();
            dict[0] = new List<int>();

            foreach (var edge in edges)
            {
                if (!dict.TryGetValue(edge[0], out var list0))
                    dict[edge[0]] = list0 = new();

                if (!dict.TryGetValue(edge[1], out var list1))
                    dict[edge[1]] = list1 = new();

                list0.Add(edge[1]);
                list1.Add(edge[0]);
            }

            return dict;
        }
    }
}