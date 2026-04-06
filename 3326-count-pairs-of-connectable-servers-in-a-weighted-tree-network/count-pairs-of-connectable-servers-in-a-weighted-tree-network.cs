public class Solution
{
    public int[] CountPairsOfConnectableServers(int[][] edges, int signalSpeed)
    {
        var n = edges.Length + 1;
        var result = new int[n];
        var adj = BuildAdjacencyList(n, edges);
        // Allocated once, reused across all DFS calls
        var stack = new Stack<(int Node, int Parent, int Distance)>();

        for (var root = 0; root < n; root++)
        {
            if (adj[root].Count == 1)
                continue;

            var sum = 0;
            foreach (var (neighbor, weight) in adj[root])
            {
                // Running sum trick preserved from original
                var servers = CountServers(adj, stack, neighbor, root, weight, signalSpeed);
                result[root] += servers * sum;
                sum += servers;
            }
        }

        return result;
    }

    // Static: no captured variables, no hidden struct, no indirection
    private static int CountServers(
        List<(int Node, int Weight)>[] adj,
        Stack<(int Node, int Parent, int Distance)> stack,
        int start, int root, int initialDist, int signalSpeed)
    {
        var count = 0;
        stack.Push((start, root, initialDist));

        while (stack.Count > 0)
        {
            var (node, parent, distance) = stack.Pop();

            if (distance % signalSpeed == 0)
                count++;

            foreach (var (child, weight) in adj[node])
                if (child != parent)
                    stack.Push((child, node, distance + weight));
        }

        return count;
        // Stack is fully drained here — safe to reuse next call
    }

    private static List<(int Node, int Weight)>[] BuildAdjacencyList(int n, int[][] edges)
    {
        var adj = new List<(int Node, int Weight)>[n];
        for (var i = 0; i < n; i++)
            adj[i] = new();

        foreach (var edge in edges)
        {
            adj[edge[0]].Add((edge[1], edge[2]));
            adj[edge[1]].Add((edge[0], edge[2]));
        }

        return adj;
    }
}