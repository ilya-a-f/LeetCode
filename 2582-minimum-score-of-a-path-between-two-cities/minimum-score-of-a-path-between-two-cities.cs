public class Solution
{
    public int MinScore(int n, int[][] roads)
    {
        var roadDict = GetRoads(n, roads);
        var minScore = MinScore(roadDict);
        return minScore;
    }

    private const int startCity = 1;

    private record Road(int from, int to, int distance);

    private int MinScore(Dictionary<int, List<Road>> roadDict)
    {
        var minScore = int.MaxValue;
        var visited = new HashSet<int>();
        var cities = new Queue<int>();
        cities.Enqueue(startCity);

        while (cities.TryDequeue(out var city))
        {
            if (visited.Add(city))
            {
                var roads = roadDict[city];
                foreach (var road in roads)
                {
                    cities.Enqueue(road.to);
                    minScore = Math.Min(minScore, road.distance);
                }
            }
        }

        return minScore;
    }

    private Dictionary<int, List<Road>> GetRoads(int n, int[][] roads)
    {
        var dict = new Dictionary<int, List<Road>>();

        foreach (var i in Enumerable.Range(1, n))
        {
            dict.Add(i, new List<Road>());
        }

        foreach (var road in roads)
        {
            var a = road[0];
            var b = road[1];
            var distance = road[2];
            dict[a].Add(new (a, b, distance));
            dict[b].Add(new (b, a, distance));
        }

        return dict;
    }
}