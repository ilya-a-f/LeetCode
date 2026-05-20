public class Solution
{
    public double MaxProbability(
        int n, int[][] edges,
        double[] succProb,
        int start_node,
        int end_node)
    {
        var comparer = Comparer<double>.Create((a, b) => b.CompareTo(a));
        var queue = new PriorityQueue<int, double>(comparer);
        var probabilities = new double[n];
        var adj = BuildAdjacencyArr();

        queue.Enqueue(start_node, 1d);
        probabilities[start_node] = 1;

        while (queue.TryDequeue(out var curr, out var currProb))
        {
            if (curr == end_node)
                return currProb;

            if (probabilities[curr] > currProb)
                continue;

            foreach (var (next, prob) in adj[curr])
            {
                var nextProb = currProb * prob;

                if (probabilities[next] < nextProb)
                {
                    queue.Enqueue(next, nextProb);
                    probabilities[next] = nextProb;
                }
            }
        }

        return 0d;

        List<(int, double)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, double)>[n];

            for (var j = 0; j < n; j++)
                arr[j] = new();

            for (var i = 0; i < edges.Length; i++)
            {
                var a = edges[i][0];
                var b = edges[i][1];
                var prob = succProb[i];
                arr[a].Add((b, prob));
                arr[b].Add((a, prob));
            }

            return arr;
        }
    }
}