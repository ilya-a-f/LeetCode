public class Solution
{
    public int MinCost(int n, int[][] edges, int k)
    {
        var list = BuildAdjacencyList(out var min, out var max);
        var left = min;
        var right = max;

        while (left <= right)
        {
            var money = left + (right - left) / 2;

            if (CheckCost(money))
                right = money - 1;
            else
                left = money + 1;
        }

        return left > max ? -1 : left;

        bool CheckCost(int money)
        {
            var queue = new Queue<int>([0]);
            var visited = new bool[n];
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

        List<(int Next, int Cost)>[] BuildAdjacencyList(out int min, out int max)
        {
            min = int.MaxValue;
            max = int.MinValue;
            var list = new List<(int Next, int Cost)>[n];

            for (var i = 0; i < n; i++)
                list[i] = new();

            foreach (var edge in edges)
            {
                var (u, v, w) = (edge[0], edge[1], edge[2]);
                list[u].Add((v, w));
                list[v].Add((u, w));
                min = Math.Min(min, w);
                max = Math.Max(max, w);
            }

            return list;
        }
    }
}