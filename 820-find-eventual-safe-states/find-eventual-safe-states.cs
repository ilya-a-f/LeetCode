public class Solution
{
    public IList<int> EventualSafeNodes(int[][] graph)
    {
        var n = graph.Length;
        var isSafe = new bool?[n];
        var current = new bool[n];
        var result = new List<int>();

        for (var i = 0; i < n; i++)
        {
            if (isSafe[i] ?? IsSafe(i))
                result.Add(i);
        }

        return result;

        bool IsSafe(int node)
        {
            if (current[node])
                return false;
            
            if (isSafe[node].HasValue)
                return isSafe[node].Value;

            current[node] = true;
            isSafe[node] = true;

            foreach (var next in graph[node])
            {
                isSafe[node] &= IsSafe(next);
                if (isSafe[node] != true)
                    break;
            }

            current[node] = false;
            return isSafe[node] ?? throw new Exception("Invalid state");
        }
    }
}