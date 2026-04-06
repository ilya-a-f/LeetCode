public class Solution
{
    public int[] CountPairsOfConnectableServers(int[][] edges, int signalSpeed)
    {
        var n = edges.Length + 1;

        if (n == 2) return new int[2] {0, 0};

        var result = new int[n];
        var adj = BuildAdjacencyArray();

        for (var root = 0; root < n; root++)
        {
            if (adj[root].Length == 1)
                continue;

            var sum = 0;

            foreach (var (node, weight) in adj[root])
            {
                var servers = Dfs(node, root, weight);
                result[root] += servers * sum;
                sum += servers;
            }
        }

        return result;

        int Dfs(int node, int parent, int distance)
        {
            var count = (distance % signalSpeed == 0) ? 1 : 0;

            foreach (var (child, weight) in adj[node])
            {
                if (child == parent)
                    continue;
                
                count += Dfs(child, node, distance + weight);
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