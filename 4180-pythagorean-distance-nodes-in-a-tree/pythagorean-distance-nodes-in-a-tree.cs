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

            for (var i = 0; i < n; i++)
                list[i] = new();

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];

                list[u].Add(v);
                list[v].Add(u);
            }

            return list;
        }

        static int[] FindDistances(int root, int n, List<int>[] list)
        {
            var distances = new int[n];
            var queue = new Queue<int>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();

                foreach (var child in list[node])
                {
                    if (distances[child] == 0 && child != root)
                    {
                        distances[child] = distances[node] + 1;
                        queue.Enqueue(child);
                    }
                }
            }

            return distances;
        }
    }
}