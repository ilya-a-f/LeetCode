public class Solution
{
    public int NetworkDelayTime(int[][] times, int n, int k)
    {
        var received = 0;
        var delays = new int[n];
        var adj = BuildAdjacencyArr();
        var queue = new PriorityQueue<int, int>();

        Array.Fill(delays, int.MaxValue);
        queue.Enqueue(k - 1, 0);
        delays[k - 1] = 0;

        while (queue.TryDequeue(out var curr, out var currTime))
        {
            if (delays[curr] < currTime)
                continue;

            if (++received == n)
                return currTime;

            foreach (var (next, time) in adj[curr])
            {
                var nextTime = currTime + time;

                if (delays[next] > nextTime)
                {
                    delays[next] = nextTime;
                    queue.Enqueue(next, nextTime);
                }
            }
        }

        return -1;

        List<(int, int)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();

            foreach (var time in times)
            {
                var u = time[0] - 1;
                var v = time[1] - 1;
                var w = time[2];
                arr[u].Add((v, w));
            }

            return arr;
        }
    }
}