public class Solution
{
    public bool LeadsToDestination(int n, int[][] edges, int source, int destination)
    {
        var adj = BuildAdjacencyArr();
        var visited = new BitArray(n);
        var current = new BitArray(n);
        var pathExists = false;
        visited[source] = true;

        return IsValid(source) && pathExists;

        bool IsValid(int node)
        {
            if (node == destination)
                pathExists = true;

            if (adj[node].Count == 0)
                return node == destination;

            current[node] = true;

            foreach (var next in adj[node])
            {
                if (current[next])
                    return false;

                if (visited[next])
                    continue;
                
                visited[next] = true;

                if (!IsValid(next))
                    return false;
            }

            current[node] = false;
            return true;
        }

        List<int>[] BuildAdjacencyArr()
        {
            var adj = new List<int>[n];
            
            for (var i = 0; i < n; i++)
                adj[i] = new List<int>();

            foreach (var edge in edges)
                adj[edge[0]].Add(edge[1]);

            return adj;
        }
    }
}