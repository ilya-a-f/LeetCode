public class Solution
{
    public int SpecialNodes(int n, int[][] edges, int x, int y, int z)
    {
        var result = 0;
        var dict = GetAdjacencyList();

        var dx = FindDistances(x);
        var dy = FindDistances(y);
        var dz = FindDistances(z);

        for (var i = 0; i < n; i++)
        {
            var max = Math.Max(dx[i], Math.Max(dy[i], dz[i]));
            var min = Math.Min(dx[i], Math.Min(dy[i], dz[i]));
            var mid = dx[i] + dy[i] + dz[i] - max - min;

            if (min * min + mid * mid == max * max)
                result += 1;
        }

        return result;

        List<int>[] GetAdjacencyList()
        {
            var list = new List<int>[n];

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];

                list[u] ??= new();
                list[v] ??= new();

                list[u].Add(v);
                list[v].Add(u);
            }

            return list;
        }

        int[] FindDistances(int root)
        {
            var distances = new int[n];
            var queue = new Queue<(int, int)>();
            queue.Enqueue((root, -1));

            for (var distance = 0; queue.Count > 0; distance++)
            for (var count = queue.Count; count > 0; count--)
            {
                var (node, parent) = queue.Dequeue();
                distances[node] = distance;

                foreach (var child in dict[node])
                {
                    if (child != parent)
                        queue.Enqueue((child, node));
                }
            }

            return distances;
        }
    }
}