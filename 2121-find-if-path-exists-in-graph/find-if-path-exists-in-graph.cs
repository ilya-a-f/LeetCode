public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var edgeDict = new Dictionary<int, List<int>>();
        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            edgeDict[u] = edgeDict.GetValueOrDefault(u) ?? new List<int>();
            edgeDict[v] = edgeDict.GetValueOrDefault(v) ?? new List<int>();
            edgeDict[u].Add(v);
            edgeDict[v].Add(u);
        }

        var queue = new Queue<int>([source]);
        var visited = new HashSet<int>([source]);

        while (queue.Any())
        {
            var current = queue.Dequeue();
            if (current == destination)
                return true;
            visited.Add(current);

            var nextVertices = edgeDict.GetValueOrDefault(current) ?? new List<int>();
            foreach (var next in nextVertices)
                if (visited.Add(next))
                    queue.Enqueue(next);
        }

        return false;
    }
}