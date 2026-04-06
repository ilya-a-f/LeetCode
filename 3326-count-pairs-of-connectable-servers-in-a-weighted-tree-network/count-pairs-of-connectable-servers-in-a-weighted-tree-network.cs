public class Solution
{
    public int[] CountPairsOfConnectableServers(int[][] edges, int signalSpeed)
    {
        var n = edges.Length + 1;
        var result = new int[n];
        var adj = BuildAdjacencyArray();

        for (var root = 0; root < n; root++)
        {
            var count = adj[root].Count;
            var servers = new List<int>(count);

            foreach (var (node, weight) in adj[root])
            {
                var server = Dfs(node, root, weight);
                servers.Add(server);
            }

            for (var i = 0; i < servers.Count; i++)
            for (var j = i + 1; j < servers.Count; j++)
                result[root] += servers[i] * servers[j];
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