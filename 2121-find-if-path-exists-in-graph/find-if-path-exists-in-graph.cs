public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var edgesDict = new Dictionary<int, List<int>>();
        var visited = new HashSet<int>([source]);
        var stack = new Stack<int>([source]);

        if (source == destination)
            return true;

        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            edgesDict[u] = edgesDict.GetValueOrDefault(u) ?? new();
            edgesDict[v] = edgesDict.GetValueOrDefault(v) ?? new();
            edgesDict[u].Add(v);
            edgesDict[v].Add(u);
        }

        while (stack.Any())
        {
            var current = stack.Pop();

            var nextEdges = edgesDict.GetValueOrDefault(current) ?? new();
            foreach (var next in nextEdges)
            {
                if (next == destination)
                    return true;

                if (visited.Add(next))
                    stack.Push(next);
            }
        }

        return false;
    }
}