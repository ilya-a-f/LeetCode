public class Solution
{
    public int CountRestrictedPaths(int n, int[][] edges)
    {
        var adj = BuildAdjacencyArr(n, edges);
        var distances = CalculateDistances(n, adj);
        return CalculatePathsCount(n, adj, distances);

        static int CalculatePathsCount(
            int n, List<(int, int)>[] adj, long[] distances)
        {
            var counts = new int[n + 1];
            var visited = new bool[n + 1];
            counts[1] = 1;
            return Dfs(n);

            int Dfs(int curr, int level = 0)
            {
                if (visited[curr] || curr == 1)
                    return counts[curr];
                
                visited[curr] = true;
                //var padding = new string('\t', level);

                //Console.WriteLine($"{padding}entering curr={curr}");
                foreach (var (next, _) in adj[curr])
                {
                    //Console.Write($"{padding}> next={next}...");
                    if (distances[curr] < distances[next])
                    {
                        //Console.WriteLine("ok");
                        counts[curr] += Dfs(next, level + 1);
                        counts[curr] %= 1_000_000_007;
                    }
                    else
                    {
                        //Console.WriteLine("fail");
                    }
                }

                //Console.WriteLine($"{padding}leaving curr={curr} count={counts[curr]}");

                return counts[curr];
            }
        }

        static long[] CalculateDistances(int n, List<(int, int)>[] adj)
        {
            var distances = new long[n + 1];
            var queue = new PriorityQueue<int, long>();

            Array.Fill(distances, long.MaxValue);
            queue.Enqueue(n, 0);
            distances[n] = 0;

            while (queue.TryDequeue(out var curr, out var currDist))
            {
                if (distances[curr] < currDist)
                    continue;
                
                foreach (var (next, weight) in adj[curr])
                {
                    var nextDist = currDist + weight;

                    if (distances[next] > nextDist)
                    {
                        distances[next] = nextDist;
                        queue.Enqueue(next, nextDist);
                    }
                }
            }

            return distances;
        }

        static List<(int, int)>[] BuildAdjacencyArr(int n, int[][] edges)
        {
            var arr = new List<(int, int)>[n + 1];
            
            for (var i = 1; i <= n; i++)
                arr[i] = new();
            
            foreach (var edge in edges)
            {
                var u = edge[0];
                var v = edge[1];
                var weight = edge[2];
                arr[u].Add((v, weight));
                arr[v].Add((u, weight));
            }

            return arr;
        }
    }
}