public class Solution
{
    public int CountPaths(int n, int[][] roads)
    {
        var adj = BuildAdjacencyArr(n, roads);
        var times = CalculateTimes(adj);
        var queue = new PriorityQueue<int, long>();
        var visited = new bool[n];
        var counts = new long[n];
        var counter = 0;

        queue.Enqueue(0, 0);
        visited[0] = true;
        counts[0] = 1;
        
        while (queue.TryDequeue(out var curr, out var time))
        //for (var curr = 0; curr < n; curr++)
        {
            //Console.WriteLine($"curr={curr}");

            foreach (var (next, cost) in adj[curr])
            {
                if (times[curr] - cost == times[next])
                {
                    counter += 1;
                    //Console.WriteLine($"\tnext={next}");
                    counts[next] += counts[curr];
                    counts[next] %= 1_000_000_007;

                    if (!visited[next])
                    {
                        visited[next] = true;
                        queue.Enqueue(next, time + cost);
                    }
                }
            }
        }

/*
        Console.WriteLine("counter=" + counter);
        Console.WriteLine("times=" + string.Join(",", times));
        Console.WriteLine("counts=" + string.Join(",", counts));
        */

        return (int)(counts[n - 1]);

        static long[] CalculateTimes(List<(int, long)>[] adj)
        {
            var n = adj.Length;
            var queue = new PriorityQueue<int, long>();
            var times = new long[n];

            Array.Fill(times, long.MaxValue);
            queue.Enqueue(n - 1, 0);
            times[n - 1] = 0;

            while (queue.TryDequeue(out var curr, out var currTime))
            {
                //if (curr == 0)
                  //  break;
                
                if (times[curr] < currTime)
                    continue;
                
                foreach (var (next, time) in adj[curr])
                {
                    var nextTime = currTime + time;

                    if (times[next] > nextTime)
                    {
                        times[next] = nextTime;
                        queue.Enqueue(next, nextTime);
                    }
                }
            }

            return times;
        }

        static List<(int, long)>[] BuildAdjacencyArr(int n, int[][] roads)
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