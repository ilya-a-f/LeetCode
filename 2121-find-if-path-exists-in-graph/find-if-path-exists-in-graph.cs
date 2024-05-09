public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var edgeDict = new List<int>[n];

        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            edgeDict[u] ??= new();
            edgeDict[v] ??= new();
            edgeDict[u].Add(v);
            edgeDict[v].Add(u);
        }

        var queue = new Stack<int>();
        var visited = new bool[n];
        visited[source] = true;
        queue.Push(source);

        while (queue.Any())
        {
            var current = queue.Pop();
            if (current == destination)
                return true;
            
            if (edgeDict[current] == null)
                continue;

            foreach (var next in edgeDict[current])
            {
                if (!visited[next])
                {
                    visited[next] = true;
                    queue.Push(next);
                }
            }
        }

        return false;
    }
}