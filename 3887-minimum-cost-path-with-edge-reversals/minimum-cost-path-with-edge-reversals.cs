public class Solution
{
    public int MinCost(int n, int[][] edges)
    {
        var costs = new int[n];
        var adj = BuildAdjacencyArr();
        var queue = new PriorityQueue<int, int>();

        Array.Fill(costs, int.MaxValue);
        queue.Enqueue(0, 0);
        costs[0] = 0;

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            if (curr == n - 1)
                return currCost;
            
            if (costs[curr] < currCost)
                continue;
            
            foreach (var (next, cost) in adj[curr])
            {
                var nextCost = currCost + cost;

                if (costs[next] > nextCost)
                {
                    costs[next] = nextCost;
                    queue.Enqueue(next, nextCost);
                }
            }
        }

        return -1;

        List<(int, int)>[] BuildAdjacencyArr()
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
                arr[v].Add((u, w * 2));
            }

            return arr;
        }        
    }
}