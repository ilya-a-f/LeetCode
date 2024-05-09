public class Solution
{
    public bool ValidPath(int n, int[][] edges, int source, int destination)
    {
        var edgesDict = new Dictionary<int, List<int>>();
        var visited = new HashSet<int>([source]);
        var stack = new Stack<int>([source]);

        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            var a = edgesDict[u] = edgesDict.GetValueOrDefault(u) ?? new();
            var b = edgesDict[v] = edgesDict.GetValueOrDefault(v) ?? new();
            a.Add(v);
            b.Add(u);
        }

        while (stack.Any())
        {
            var current = stack.Pop();
            if (current == destination)
                return true;
            
            if (edgesDict[current] == null)
                continue;

            foreach (var next in edgesDict[current])
                if (visited.Add(next))
                    stack.Push(next);
        }

        return false;
    }
}