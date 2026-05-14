public class Solution
{
    public IList<int> EventualSafeNodes(int[][] graph)
    {
        var n = graph.Length;
        var isSafe = new bool?[n];
        var processing = new bool[n];
        var result = new List<int>();
        var stack = new Stack<(int, bool)>();

        for (var i = 0; i < n; i++)
        {
            if (isSafe[i] ?? IsSafe(i))
                result.Add(i);
        }

        return result;

        bool IsSafe(int node)
        {
            stack.Push((node, false));

            while (stack.Count > 0)
            {
                var (curr, done) = stack.Pop();

                if (!done)
                {
                    stack.Push((curr, true));
                    processing[curr] = true;

                    foreach (var next in graph[curr])
                    {
                        if (processing[next])
                            isSafe[next] = false;
                        else if (isSafe[next] == null)
                            stack.Push((next, false));
                    }
                }
                
                if (done)
                {
                    isSafe[curr] ??= true;

                    foreach (var next in graph[curr])
                    {
                        isSafe[curr] &= isSafe[next];

                        if (isSafe[curr] != true)
                            break;
                    }

                    processing[curr] = false;
                }
            }

            return isSafe[node].Value;
        }
    }
}