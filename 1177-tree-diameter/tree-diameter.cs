public class Solution
{
    public int TreeDiameter(int[][] edges)
    {
        var maxDiameter = 0;
        var n = edges.Length + 1;
        var dict = GetAdjacencyDictionary(n, edges);
        MaxHeight(0, -1);
        return maxDiameter;

        int MaxHeight(int node, int parent)
        {
            var children = dict[node];
            var maxHeight1 = 0;
            var maxHeight2 = 0;

            foreach (var child in children)
            {
                if (child == parent)
                    continue;

                var height = MaxHeight(child, node);
                maxHeight2 = Math.Max(maxHeight2, Math.Min(maxHeight1, height));
                maxHeight1 = Math.Max(maxHeight1, height);
            }

            var diameter = maxHeight1 + maxHeight2;
            maxDiameter = Math.Max(diameter, maxDiameter);
            return maxHeight1 + 1;
        }

        Dictionary<int, List<int>> GetAdjacencyDictionary(int n, int[][] edges)
        {
            var dict = new Dictionary<int, List<int>>();
            dict[0] = new();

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