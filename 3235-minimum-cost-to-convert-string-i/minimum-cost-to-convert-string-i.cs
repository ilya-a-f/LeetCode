public class Solution
{
    const int Size = 'z' - 'a' + 1;

    public long MinimumCost(
        string source, string target,
        char[] original, char[] changed, int[] cost)
    {
        var adj = BuildAdjacencyArr();
        var costs = new long[Size];
        var minCosts = new long[Size][];
        var queue = new PriorityQueue<int, long>();
        var result = 0L;

        for (var i = 0; i < Size; i++)
        {
            minCosts[i] = new long[Size];
            Array.Fill(minCosts[i], long.MaxValue);
        }

        for (var i = 0; i < source.Length; i++)
        {
            var (from, to) = (source[i] - 'a', target[i] - 'a');
            if (from == to)
                continue;
            
            if (minCosts[from][to] == long.MaxValue)
                minCosts[from][to] = GetMinCost(from, to);

            if (minCosts[from][to] == -1)
                return -1;

            result += minCosts[from][to];
        }

        return result;

        long GetMinCost(int from, int to)
        {
            Array.Fill(costs, long.MaxValue);
            costs[from] = 0L;

            queue.Clear();
            queue.Enqueue(from, 0);

            while (queue.TryDequeue(out var curr, out var currCost))
            {
                if (curr == to)
                    return currCost;

                if (costs[curr] < currCost)
                    continue;

                for (var next = 0; next < Size; next++)
                {
                    var cost = adj[curr][next];
                    if (cost == int.MaxValue)
                        continue;

                    var nextCost = currCost + cost;

                    if (costs[next] > nextCost)
                    {
                        costs[next] = nextCost;
                        queue.Enqueue(next, nextCost);
                    }
                }
            }

            return -1;
        }

        int[][] BuildAdjacencyArr()
        {
            var n = original.Length;
            var arr = new int[Size][];

            for (var i = 0; i < Size; i++)
            {
                arr[i] = new int[Size];
                Array.Fill(arr[i], int.MaxValue);
            }

            for (var i = 0; i < n; i++)
            {
                var to = changed[i] - 'a';
                var from = original[i] - 'a';
                arr[from][to] = Math.Min(arr[from][to], cost[i]);
            }

            return arr;
        }
    }
}