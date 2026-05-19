public class Solution
{
    public int FindTheCity(int n, int[][] edges, int distanceThreshold)
    {
        var adj = BuildAdjacencyArr();
        var queue = new PriorityQueue<int, int>();
        var visited = new bool[n];
        var distances = new int[n];
        var resultCity = 0;
        var resultCount = CountNeighbors(0);

        for (var i = 1; i < n; i++)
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
            var count = -1;
            Array.Clear(visited);
            queue.Enqueue(city, 0);
            Array.Fill(distances, int.MaxValue);

            while (queue.TryDequeue(out var from, out var dist))
            {
                if (visited[from])
                    continue;

                count += 1;
                visited[from] = true;
                distances[from] = dist;

                foreach (var (to, weight) in adj[from])
                {
                    var distance = distances[from] + weight;

                    if (distance < distances[to] &&
                        distance <= distanceThreshold)
                    {
                        //distances[to] = distance;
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