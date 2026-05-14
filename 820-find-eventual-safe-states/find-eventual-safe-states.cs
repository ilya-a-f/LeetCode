public class Solution
{
    public IList<int> EventualSafeNodes(int[][] graph)
    {
        var n = graph.Length;
        var isSafe = new bool?[n];
        var visited = new bool[n];
        var result = new List<int>(n);
        var stack = new Stack<int>(n);

        for (var i = 0; i < n; i++)
        {
            if (isSafe[i] ?? IsSafe(i))
                result.Add(i);
        }

        return result;

        bool IsSafe(int node)
        {
            stack.Push(node);

            while (stack.TryPop(out var curr))
            {
                if (!visited[curr])
                {
                    stack.Push(curr);
                    visited[curr] = true;

                    foreach (var next in graph[curr])
                    {
                        if (!visited[next])
                            stack.Push(next);
                        else if (isSafe[next] == null)
                            isSafe[next] = false;
                    }
                }
                else if (isSafe[curr] == null)
                {
                    isSafe[curr] = true;

                    foreach (var next in graph[curr])
                    {
                        isSafe[curr] &= isSafe[next];

                        if (isSafe[curr] != true)
                            break;
                    }
                }
            }

            return isSafe[node].Value;
        }
    }
}