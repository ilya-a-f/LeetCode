public class Solution
{
    public int MinCost(int n, int[][] edges, int k)
    {
        var adj = BuildAdjacencyList(out var minCost, out var maxCost);
        var queue = new Queue<int>();
        var visited = new bool[n];

        var left = minCost;
        var right = maxCost;

        while (left <= right)
        {
            var money = left + (right - left) / 2;

            if (CheckCost(money))
                right = money - 1;
            else
                left = money + 1;
        }

        return left > maxCost ? -1 : left;

        bool CheckCost(int money)
        {
            queue.Clear();
            queue.Enqueue(0);
            Array.Fill(visited, false);
            visited[0] = true;

            for (var distance = 0; distance < k; distance++)
            for (var count = queue.Count; count > 0; count--)
            {
                var curr = queue.Dequeue();

                foreach (var (next, cost) in adj[curr])
                {
                    if (visited[next] || cost > money)
                        continue;

                    if (next == n - 1)
                        return true;

                    visited[next] = true;
                    queue.Enqueue(next);
                }
            }

            return false;
        }

        List<(int Next, int Cost)>[] BuildAdjacencyList(
            out int minCost,
            out int maxCost)
        {
            var adj = new List<(int Next, int Cost)>[n];
            minCost = int.MaxValue;
            maxCost = int.MinValue;

            for (var i = 0; i < n; i++)
                adj[i] = new();

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                var w = edge[2];
                adj[u].Add((v, w));
                adj[v].Add((u, w));
                minCost = Math.Min(w, minCost);
                maxCost = Math.Max(w, maxCost);
            }

            return adj;
        }
    }
}