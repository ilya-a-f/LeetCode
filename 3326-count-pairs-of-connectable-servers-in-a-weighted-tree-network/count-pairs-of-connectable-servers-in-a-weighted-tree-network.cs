public class Solution
{
    public int[] CountPairsOfConnectableServers(int[][] edges, int signalSpeed)
    {
        var n = edges.Length + 1;
        var adj = BuildAdjacencyArray();
        var result = new int[n];

        for (var root = 0; root < n; root++)
            result[root] = CountConnectableThrough(root);

        return result;

        int CountConnectableThrough(int root)
        {
            if (adj[root].Count < 2)
                return 0;

            var sum = 0;
            var connected = 0;

            foreach (var (startNode, startWeight) in adj[root])
            {
                var count = 0;
                var stack = new Stack<(int, int, int)>();
                stack.Push((startNode, startWeight, root));

                while (stack.TryPop(out var next))
                {
                    var (node, distance, parent) = next;
                    if (distance % signalSpeed == 0)
                        count += 1;

                    foreach (var (child, weight) in adj[node])
                    {
                        if (child != parent)
                            stack.Push((child, distance + weight, node));
                    }
                }

                connected += count * sum;
                sum += count;
            }

            return connected;
        }

        List<(int Server, int Weight)>[] BuildAdjacencyArray()
        {
            var adj = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                adj[i] = new();

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                var weight = edge[2];
                adj[a].Add((b, weight));
                adj[b].Add((a, weight));
            }

            return adj;
        }
    }
}