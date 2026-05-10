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
        var state = new State[n];
        return IsValid(source);

        bool IsValid(int node)
        {
            switch (state[node])
            {
                case Unvisited: break;
                case InProgress: return false;
                case Invalid: return false;
                case Valid: return true;
            }

            state[node] = InProgress;

            if (adj[node].Count == 0)
            {
                var valid = node == destination;
                state[node] = valid ? Valid : Invalid;
                return valid;
            }

            foreach (var next in adj[node])
            {
                if (!IsValid(next))
                    return false;
            }

            state[node] = Valid;
            return true;
        }

        List<int>[] BuildAdjacencyArr()
        {
            var adj = new List<int>[n];
            
            for (var i = 0; i < n; i++)
                adj[i] = new List<int>();

            foreach (var edge in edges)
                adj[edge[0]].Add(edge[1]);

            return adj;
        }
    }
}