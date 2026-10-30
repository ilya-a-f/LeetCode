public class Solution
{
    public int ShortestPath(int n, int[][] edges, string labels, int k)
    {
        var queue = new PriorityQueue<(int, int), int>();
        var adj = BuildAdjacencyArr();
        var costs = new int[n, k];

        for (var i = 0; i < n; i++)
        for (var j = 0; j < k; j++)
            costs[i, j] = int.MaxValue;

        queue.Enqueue((0, 0), 0);
        costs[0, 0] = 0;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            var (currNode, currCount) = curr;

            if (costs[currNode, currCount] < currCost)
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

                if (costs[nextNode, nextCount] <= nextCost)
                    continue;

                queue.Enqueue((nextNode, nextCount), nextCost);
                costs[nextNode, nextCount] = nextCost;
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