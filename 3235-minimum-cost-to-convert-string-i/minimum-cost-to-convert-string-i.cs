public class Solution
{
    public long MinimumCost(
        string source, string target,
        char[] original, char[] changed, int[] cost)
    {
        var adj = BuildAdjacencyDict();
        var costs = new long['z' + 1];
        var minCosts = new long['z' + 1][];
        var queue = new PriorityQueue<char, long>();
        var result = 0L;

        for (var c = 'a'; c <= 'z'; c++)
        {
            minCosts[c] = new long['z' + 1];
            Array.Fill(minCosts[c], long.MaxValue);
        }

        for (var i = 0; i < source.Length; i++)
        {
            var (from, to) = (source[i], target[i]);
            if (from == to)
                continue;
            
            var minCost = minCosts[from][to];
            if (minCost == long.MaxValue)
                minCost = minCosts[from][to] = GetMinCost(from, to);

            if (minCost == -1)
                return -1;

            result += minCost;
        }

        return result;

        long GetMinCost(char from, char to)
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

                if (!adj.TryGetValue(curr, out var options))
                    continue;

                foreach (var (next, cost) in options)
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
        }

        Dictionary<char, List<(char, int)>> BuildAdjacencyDict()
        {
            var n = original.Length;
            var dict = new Dictionary<char, List<(char, int)>>();

            for (var i = 0; i < n; i++)
            {
                if (!dict.TryGetValue(original[i], out var list))
                    dict[original[i]] = list = new();

                list.Add((changed[i], cost[i]));
            }

            return dict;
        }
    }
}