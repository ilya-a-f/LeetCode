public class Solution
{
    public double MaxProbability(
        int n, int[][] edges,
        double[] succProb,
        int start_node,
        int end_node)
    {
        var adj = BuildAdjacencyArr();
        var comparer = Comparer<double>.Create((a, b) => b.CompareTo(a));
        var queue = new PriorityQueue<int, double>(comparer);
        var probabilities = new double[n];
        queue.Enqueue(start_node, 1);
        probabilities[start_node] = 1;

        while (queue.TryDequeue(out var curr, out var currProb))
        {
            if (curr == end_node)
                return currProb;
            
            if (currProb < probabilities[curr])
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

        return 0;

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