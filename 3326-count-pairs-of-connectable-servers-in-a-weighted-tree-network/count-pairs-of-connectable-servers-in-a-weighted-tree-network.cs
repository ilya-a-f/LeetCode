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
            if (adj[root].Length < 2)
                return 0;

            var sum = 0;
            var connected = 0;
            var stack = new Stack<(int Server, int Parent, int Weight)>();

            foreach (var start in adj[root])
            {
                var count = 0;
                stack.Push((start.Server, root, start.Weight));

                while (stack.TryPop(out var next))
                {
                    var (node, parent, distance) = next;
                    if (distance % signalSpeed == 0)
                        count += 1;

                    foreach (var (child, weight) in adj[node])
                    {
                        if (child != parent)
                            stack.Push((child, node, distance + weight));
                    }
                }

                connected += count * sum;
                sum += count;
            }

            return connected;
        }

        (int Server, int Weight)[][] BuildAdjacencyArray()
        {
            var adj = new (int, int)[n][];
            var indegree = new int[n];

            foreach (var edge in edges)
            {
                indegree[edge[0]] += 1;
                indegree[edge[1]] += 1;
            }

            for (var i = 0; i < n; i++)
            {
                var size = indegree[i];
                adj[i] = new (int, int)[size];
            }

            Array.Fill(indegree, 0);

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                var weight = edge[2];
                adj[a][indegree[a]++] = (b, weight);
                adj[b][indegree[b]++] = (a, weight);
            }

            return adj;
        }
    }
}