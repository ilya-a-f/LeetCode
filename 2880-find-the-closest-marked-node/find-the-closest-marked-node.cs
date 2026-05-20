public class Solution
{
    public int MinimumDistance(
        int n, IList<IList<int>> edges,
        int s, int[] marked)
    {
        var adj = BuildAdjacencyArr();
        var set = marked.ToHashSet();
        var distances = new int[n];
        var queue = new PriorityQueue<int, int>();
        Array.Fill(distances, int.MaxValue);
        queue.Enqueue(s, 0);
        distances[s] = 0;

        while (queue.TryDequeue(out var curr, out var currDist))
        {
            if (set.Contains(curr))
                return currDist;
            
            if (distances[curr] < currDist)
                continue;
            
            foreach (var (next, weight) in adj[curr])
            {
                var nextDist = currDist + weight;

                if (distances[next] > nextDist)
                {
                    distances[next] = nextDist;
                    queue.Enqueue(next, nextDist);
                }
            }
        }

        return -1;

        List<(int Node, int Weight)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                var w = edge[2];
                arr[u].Add((v, w));
            }

            return arr;
        }
    }
}