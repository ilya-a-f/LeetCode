public class Solution
{
    public int[] CountPairsOfConnectableServers(int[][] edges, int signalSpeed)
    {
        var n = edges.Length + 1;
        var adj = BuildAdjacencyArray();
        var result = new int[n];

        for (var root = 0; root < n; root++)
        {
            if (adj[root].Length < 2)
                continue;

            var sum = 0;

            foreach (var (startNode, startWeight) in adj[root])
            {
                var servers = Dfs(startNode, startWeight, root, adj, signalSpeed);
                result[root] += servers * sum;
                sum += servers;
            }
        }

        return result;

        static int Dfs(int startNode, int startWeight, int root, (int Server, int Weight)[][] adj, int signalSpeed)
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

            return count;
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