public class Solution
{
    public int[] ShortestDistanceAfterQueries(int n, int[][] queries)
    {
        var roads = new Dictionary<int, List<int>>();

        for (var i = 0; i < n - 1; i++)
            roads[i] = new List<int>([i + 1]);
        
        return Array.ConvertAll(queries, q =>
        {
            roads[q[0]].Add(q[1]);
            return ShortestDistance();
        });

        int ShortestDistance()
        {
            var queue = new Queue<(int, int)>();
            Span<bool> visited = stackalloc bool[n];
            queue.Enqueue((0, 0));
            //visited.Add(0);

            while (queue.Any())
            {
                var (from, distance) = queue.Dequeue();
                
                foreach (var to in roads[from])
                {
                    if (to == n - 1)
                        return distance + 1;

                    if (!visited[to])
                    {
                        visited[to] = true;
                        queue.Enqueue((to, distance + 1));
                    }
                }
            }


            throw new Exception("Unreachable code");
        }
    }
}