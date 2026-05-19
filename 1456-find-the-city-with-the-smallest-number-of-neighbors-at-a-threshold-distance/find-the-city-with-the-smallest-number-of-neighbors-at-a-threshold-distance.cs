public class Solution
{
    public int FindTheCity(int n, int[][] edges, int distanceThreshold)
    {
        var adj = BuildAdjacencyArr();
        var queue = new PriorityQueue<int, int>(n);
        var visited = new bool[n];
        var distances = new int[n];
        var resultCity = int.MinValue;
        var resultCount = int.MaxValue;

        for (var i = 0; i < n; i++)
        {
            var count = CountNeighbors(i);
            if (count <= resultCount)
            {
                resultCount = count;
                resultCity = i;
            }
        }

        return resultCity;

        int CountNeighbors(int city)
        {
            Array.Clear(visited);
            Array.Fill(distances, int.MaxValue);

            var count = -1;
            distances[city] = 0;
            queue.Enqueue(city, 0);

            while (queue.TryDequeue(out var from, out var dist))
            {
                if (visited[from])
                    continue;

                count += 1;
                visited[from] = true;

                foreach (var (to, weight) in adj[from])
                {
                    var distance = distances[from] + weight;

                    if (distance < distances[to] &&
                        distance <= distanceThreshold)
                    {
                        distances[to] = distance;
                        queue.Enqueue(to, distance);
                    }
                }
            }

            return count;
        }

        List<(int, int)>[] BuildAdjacencyArr()
        {
            var arr = new List<(int, int)>[n];

            for (var i = 0; i < n; i++)
                arr[i] = new();
            
            foreach (var edge in edges)
            {
                var from = edge[0];
                var to = edge[1];
                var weight = edge[2];
                arr[from].Add((to, weight));
                arr[to].Add((from, weight));
            }

            return arr;
        }
    }
}