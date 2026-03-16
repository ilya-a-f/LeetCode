public class Solution
{
    public int SpecialNodes(int n, int[][] edges, int x, int y, int z)
    {
        var list = BuildAdjacencyList(n, edges);
        var dx = FindDistances(x, n, list);
        var dy = FindDistances(y, n, list);
        var dz = FindDistances(z, n, list);
        var result = 0;

        for (var i = 0; i < n; i++)
        {
            var max = Math.Max(dx[i], Math.Max(dy[i], dz[i]));
            var min = Math.Min(dx[i], Math.Min(dy[i], dz[i]));
            var mid = dx[i] ^ dy[i] ^ dz[i] ^ max ^ min;

            if (min * min + mid * mid == max * max)
                result += 1;
        }

        return result;

        static List<int>[] BuildAdjacencyList(int n, int[][] edges)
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

        static int[] FindDistances(int root, int n, List<int>[] list)
        {
            var distances = new int[n];
            var queue = new Queue<(int, int)>();
            queue.Enqueue((root, -1));

            for (var distance = 0; queue.Count > 0; distance++)
            for (var count = queue.Count; count > 0; count--)
            {
                var (node, parent) = queue.Dequeue();
                distances[node] = distance;

                foreach (var child in list[node])
                {
                    if (child != parent)
                        queue.Enqueue((child, node));
                }
            }

            return distances;
        }
    }
}