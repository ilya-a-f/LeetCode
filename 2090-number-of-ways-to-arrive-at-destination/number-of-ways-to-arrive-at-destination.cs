public class Solution
{
    public int CountPaths(int n, int[][] roads)
    {
        var queue = new PriorityQueue<int, long>();
        var adj = BuildAdjacencyArr();
        var counts = new int[n];
        var times = new long[n];

        Array.Fill(times, long.MaxValue);
        queue.Enqueue(0, 0);
        counts[0] = 1;
        times[0] = 0;

        while (queue.TryDequeue(out var curr, out var currTime))
        {
            if (times[curr] < currTime)
                continue;

            foreach (var (next, time) in adj[curr])
            {
                var nextTime = currTime + time;

                if (times[next] > nextTime)
                {
                    times[next] = nextTime;
                    counts[next] = counts[curr];
                    queue.Enqueue(next, nextTime);
                }
                else if (times[next] == nextTime)
                {
                    counts[next] += counts[curr];
                    counts[next] %= 1_000_000_007;
                }
            }
        }

        return counts[n - 1];

        List<(int, long)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, long)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            foreach (var road in roads)
            {
                var u = road[0];
                var v = road[1];
                var time = road[2];
                arr[u].Add((v, time));
                arr[v].Add((u, time));
            }

            return arr;
        }
    }
}