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
            edgesDict[u] = edgesDict.GetValueOrDefault(u) ?? new();
            edgesDict[v] = edgesDict.GetValueOrDefault(v) ?? new();
            edgesDict[u].Add(v);
            edgesDict[v].Add(u);
        }

        foreach (var edge in edges)
        {
            if (edge.Count() != edge.Distinct().Count())
                throw new Exception("!!!");
        }

        while (stack.Any())
        {
            var current = stack.Pop();
            if (current == destination)
                return true;

            if (edgesDict.ContainsKey(current))
                foreach (var next in edgesDict[current])
                    if (visited.Add(next))
                        stack.Push(next);
        }

        return false;
    }
}