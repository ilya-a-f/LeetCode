public class Solution
{
    public int MinCost(int n, int[][] edges, int k)
    {
        var min = int.MaxValue;
        var max = int.MinValue;
        var list = BuildAdjacencyList();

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
            var queue = new Queue<(int, int)>();
            var visited = new bool[n];
            queue.Enqueue((0, k));
            visited[0] = true;

            while (queue.Count > 0)
            {
                var (curr, repairsLeft) = queue.Dequeue();

                foreach (var (next, cost) in list[curr])
                {
                    if (visited[next] || cost > money)
                        continue;

                    if (repairsLeft > 0)
                    {
                        if (next == n - 1)
                            return true;

                        visited[next] = true;
                        queue.Enqueue((next, repairsLeft - 1));
                    }
                }
            }

            return false;
        }

        List<(int Next, int Cost)>[] BuildAdjacencyList()
        {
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