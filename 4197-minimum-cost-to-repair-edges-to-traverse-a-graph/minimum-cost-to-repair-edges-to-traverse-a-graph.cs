public class Solution {
    public int MinCost(int n, int[][] edges, int k)
    {
        var map = new Dictionary<int, HashSet<(int, int)>>();
        for (var i = 0; i < n; ++i) map[i] = new();
        foreach (var edge in edges)
        {
            var u = edge[0];
            var v = edge[1];
            var w = edge[2];
            map[u].Add((v, w));
            map[v].Add((u, w));
        }
        var queue = new Queue<(int, int)>();
        var costs = new int[n];
        queue.Enqueue((0, 0));
        for (var i = 0; i < k; ++i)
        {
            for (var _ = queue.Count; _ > 0; --_)
            {
                var (currentNode, currentCost) = queue.Dequeue();
                foreach (var (next, nextCost) in map[currentNode])
                {
                    var cost = Math.Max(nextCost, currentCost);
                    if (costs[next] == 0 || costs[next] > cost)
                    {
                        costs[next] = cost;
                        queue.Enqueue((next, cost));
                    }
                }
            }
        }
        return costs[n - 1] == 0 ? -1 : costs[n - 1];
    }
}