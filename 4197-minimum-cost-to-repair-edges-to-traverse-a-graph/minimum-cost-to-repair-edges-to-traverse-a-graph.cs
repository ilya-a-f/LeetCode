public class Solution
{
    public int MinCost(int n, int[][] edges, int k)
    {
        var list = BuildAdjacencyList(out var minCost, out var maxCost);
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

                foreach (var (next, cost) in list[curr])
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
            minCost = int.MaxValue;
            maxCost = int.MinValue;
            var list = new List<(int Next, int Cost)>[n];

            for (var i = 0; i < n; i++)
                list[i] = new();

            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                var w = edge[2];
                list[u].Add((v, w));
                list[v].Add((u, w));
                minCost = Math.Min(w, minCost);
                maxCost = Math.Max(w, maxCost);
            }

            return list;
        }
    }
}