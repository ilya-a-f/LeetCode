public class Solution
{
    public int[] ShortestDistanceAfterQueries(int n, int[][] queries)
    {
        var visit = new bool[n];
        var queue = new Queue<int>(n);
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
            queue.Clear();
            queue.Enqueue(0);
            //Array.Fill(visit, false);
            Span<bool> visit = stackalloc bool[n];

            for (var distance = 0; queue.Any(); distance++)
            {
                for (var i = queue.Count; i > 0; i--)
                {
                    var from = queue.Dequeue();

                    foreach (var to in roads[from])
                    {
                        if (to == n - 1)
                            return distance + 1;

                        if (!visit[to])
                        {
                            visit[to] = true;
                            queue.Enqueue(to);
                        }
                    }
                }
            }

            throw new Exception("Unreachable code");
        }
    }
}