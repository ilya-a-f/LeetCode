public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var edgesDict = new Dictionary<int, List<int>>(n);
        var visited = new HashSet<int>([source]);
        var stack = new Stack<int>([source]);

        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            edgesDict[u] = edgesDict.GetValueOrDefault(u) ?? [];
            edgesDict[v] = edgesDict.GetValueOrDefault(v) ?? [];
            edgesDict[u].Add(v);
            edgesDict[v].Add(u);
        }

        while (stack.Any())
        {
            var current = stack.Pop();
            if (current == destination)
                return true;

            var nextEdges = edgesDict.GetValueOrDefault(current);
            foreach (var next in nextEdges ?? [])
                if (visited.Add(next))
                    stack.Push(next);
        }

        return false;
    }
}