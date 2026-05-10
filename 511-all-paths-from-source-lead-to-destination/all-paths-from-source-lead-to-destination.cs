using static Solution.State;

public class Solution
{
    public enum State: byte
    {
        Unvisited = 0,
        InProgress,
        Invalid,
        Valid,
    };

    public bool LeadsToDestination(
        int n, int[][] edges, int source, int destination)
    {
        var adj = BuildAdjacencyArr();
        if (adj[destination].Length > 0)
            return false;

        var state = new State[n];
        return IsValid(source);

        bool IsValid(int node)
        {
            switch (state[node])
            {
                case Unvisited:
                    state[node] = InProgress;
                    break;

                case InProgress or Invalid:
                    return false;

                case Valid:
                    return true;
            }

            if (adj[node].Length == 0)
            {
                var isValid = node == destination;
                state[node] = isValid ? Valid : Invalid;
                return isValid;
            }

            foreach (var next in adj[node])
            {
                if (!IsValid(next))
                {
                    state[node] = Invalid;
                    return false;
                }
            }

            state[node] = Valid;
            return true;
        }

        int[][] BuildAdjacencyArr()
        {
            var adj = new int[n][];
            var degree = new int[n];

            foreach (var edge in edges)
                degree[edge[0]] += 1;

            for (var i = 0; i < n; i++)
                adj[i] = new int[degree[i]];

            Array.Clear(degree);

            foreach (var edge in edges)
            {
                var a = edge[0];
                var b = edge[1];
                adj[a][degree[a]++] = b;
            }

            return adj;
        }
    }
}