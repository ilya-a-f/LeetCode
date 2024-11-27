public class Solution
{
    public int[] ShortestDistanceAfterQueries(int n, int[][] queries)
    {
        var roads = new Dictionary<int, List<int>>();
        var visited = new bool[n];

        for (var i = 0; i < n - 1; i++)
            roads[i] = new List<int>([i + 1]);

        return Array.ConvertAll(queries, q =>
        {
            roads[q[0]].Add(q[1]);
            return ShortestDistance();
        });

        int ShortestDistance()
        {
            var queue = new Queue<int>([0]);
            Array.Fill(visited, false);

            for (var distance = 0; queue.Any(); distance++)
            {
                for (var i = queue.Count; i > 0; i--)
                {
                    var from = queue.Dequeue();
                    if (from == n - 1)
                        return distance;
                
                    foreach (var to in roads[from])
                    {
                        if (!visited[to])
                        {
                            visited[to] = true;
                            queue.Enqueue(to);
                        }
                    }
                }
            }

            throw new Exception("Unreachable code");
        }
    }
}