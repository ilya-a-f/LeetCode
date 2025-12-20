public class Solution
{
    public bool ValidTree(int n, int[][] edges)
    {
        var visited = new HashSet<int>();
        var list = GetAdjacencyList();
        var stack = new Stack<(int, int)>();
        stack.Push((0, -1));
        visited.Add(0);

        while (stack.Any())
        {
            var (node, parent) = stack.Pop();

            foreach (var next in list[node])
            {
                if (next == parent)
                    continue;
                
                if (!visited.Add(next))
                    return false;
                
                stack.Push((next, node));
            }
        }

        return visited.Count == n;

        List<List<int>> GetAdjacencyList()
        {
            var list = new List<List<int>>();

            for (var i = 0; i < n; i++)
            {
                list.Add(new List<int>());
            }

            foreach (var edge in edges)
            {
                list[edge[0]].Add(edge[1]);
                list[edge[1]].Add(edge[0]);
            }

            return list;
        }
    }
}