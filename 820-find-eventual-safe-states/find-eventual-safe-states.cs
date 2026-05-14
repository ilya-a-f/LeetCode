using static Solution.State;

public class Solution
{
    public enum State : byte
    {
        Unvisited = 0,
        Processing,
        Unsafe,
        Safe,
    }

    public IList<int> EventualSafeNodes(int[][] graph)
    {
        var n = graph.Length;
        var states = new State[n];
        var result = new List<int>();

        for (var i = 0; i < n; i++)
        {
            if (IsSafe(i))
                result.Add(i);
        }

        return result;

        bool IsSafe(int node)
        {
            switch (states[node])
            {
                case Unvisited:
                    var isSafe = true;
                    states[node] = Processing;
                    foreach (var next in graph[node])
                    {
                        isSafe &= IsSafe(next);
                        if (!isSafe)
                            break;
                    }

                    states[node] = isSafe ? Safe : Unsafe;
                    return isSafe;

                case Processing or Unsafe:
                    return false;

                case Safe:
                    return true;

                default:
                    throw new Exception("Invalid state");
            }
        }
    }
}