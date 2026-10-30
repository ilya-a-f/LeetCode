public class Solution
{
    public int ShortestPath(int n, int[][] edges, string labels, int k)
    {
        var queue = new PriorityQueue<(int, int), int>();
        var costs = new Dictionary<(int, int), int>();
        var adj = BuildAdjacencyArr();
        queue.Enqueue((0, 0), 0);
        costs[(0, 0)] = 0;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            var (currNode, currCount) = curr;

            if (costs[curr] < currCost)
                continue;

            if (currNode == n - 1)
                return currCost;

            foreach (var (nextNode, weight) in adj[currNode])
            {
                var nextCount = currCount + 1;
                var nextCost = currCost + weight;

                if (labels[currNode] != labels[nextNode])
                    nextCount = 0;

                if (nextCount == k)
                    continue;
                
                var next = (nextNode, nextCount);

                if (costs.GetValueOrDefault(next, int.MaxValue) > nextCost)
                {
                    costs[next] = nextCost;
                    queue.Enqueue(next, nextCost);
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