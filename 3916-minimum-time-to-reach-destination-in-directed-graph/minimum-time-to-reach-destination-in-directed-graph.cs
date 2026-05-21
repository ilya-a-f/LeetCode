public class Solution
{
    public int MinTime(int n, int[][] edges)
    {
        var queue = new PriorityQueue<int, int>();
        var adj = BuildAdjacencyArr();
        var times = new int[n];

        Array.Fill(times, int.MaxValue);
        queue.Enqueue(0, 0);
        times[0] = 0;

        while (queue.TryDequeue(out var curr, out var currTime))
        {
            if (curr == n - 1)
                return currTime;
            
            if (times[curr] < currTime)
                continue;
            
            foreach (var (next, start, end) in adj[curr])
            {
                if (end < currTime)
                    continue;
                
                var nextTime = Math.Max(start, currTime) + 1;

                if (times[next] > nextTime)
                {
                    times[next] = nextTime;
                    queue.Enqueue(next, nextTime);
                }
            }
        }

        return -1;

        List<(int Node, int Start, int End)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();
            
            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                var start = edge[2];
                var end = edge[3];
                arr[u].Add((v, start, end));
            }

            return arr;
        }
    }
}