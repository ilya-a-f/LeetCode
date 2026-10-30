public class Solution
{
    public int ShortestPath(int n, int[][] edges, string labels, int k)
    {
        var queue = new PriorityQueue<(int, int), int>();
        var adj = BuildAdjacencyArr();
        var costs = new int[n, k + 1];

        for (var i = 0; i < n; i++)
        for (var j = 0; j <= k; j++)
            costs[i, j] = int.MaxValue;

        queue.Enqueue((0, 1), 0);
        costs[0, 1] = 0;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            var (currNode, currCount) = curr;

            if (costs[currNode, currCount] < currCost)
                continue;

            if (currNode == n - 1)
                return currCost;

            foreach (var (nextNode, weight) in adj[currNode])
            {
                var nextCost = currCost + weight;
                var nextCount = labels[currNode] == labels[nextNode]
                    ? currCount + 1 : 1;

                if (nextCount <= k &&
                    nextCost < costs[nextNode, nextCount])
                {
                    costs[nextNode, nextCount] = nextCost;
                    queue.Enqueue((nextNode, nextCount), nextCost);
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