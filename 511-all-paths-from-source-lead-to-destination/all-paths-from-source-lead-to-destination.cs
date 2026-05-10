public class Solution
{
    const byte Unvisited = 0;
    const byte InProgress = 1;
    const byte Completed = 2;

    public bool LeadsToDestination(
        int n, int[][] edges, int source, int destination)
    {
        var adj = BuildAdjacencyArr();
        var state = new byte[n];
        return IsValid(source);

        bool IsValid(int node)
        {
            switch (state[node])
            {
                case Unvisited: break;
                case InProgress: return false;
                case Completed: return true;
            }

            state[node] = InProgress;

            if (adj[node].Count == 0)
            {
                state[node] = Completed;
                return node == destination;
            }

            foreach (var next in adj[node])
            {
                if (!IsValid(next))
                    return false;
            }

            state[node] = Completed;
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