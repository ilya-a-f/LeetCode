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
        var stack = new Stack<int>();

        for (var i = 0; i < n; i++)
        {
            if (IsSafe(i))
                result.Add(i);
        }

        return result;

        bool IsSafe(int node)
        {
            if (states[node] == Unvisited)
                stack.Push(node);

            while (stack.TryPop(out var curr))
            {
                switch (states[curr])
                {
                    case Unvisited:
                        stack.Push(curr);
                        states[curr] = Processing;

                        foreach (var next in graph[curr])
                        {
                            if (states[next] == Unvisited)
                                stack.Push(next);

                            if (states[next] == Processing)
                                states[next] = Unsafe;
                        }

                        break;

                    case Processing:
                        var isSafe = true;
                        foreach (var next in graph[curr])
                            isSafe &= states[next] == Safe;

                        states[curr] = isSafe ? Safe : Unsafe;
                        break;
                }
            }

            return states[node] switch
            {
                Safe => true,
                Unsafe => false,
                _ => throw new Exception("Invalid state"),
            };
        }
    }
}