public class Solution
{
    public long MaximumImportance(int n, int[][] roads)
    {
        var connections = new long[n];

        foreach (var road in roads)
        {
            var a = road[0];
            var b = road[1];
            connections[a] += 1;
            connections[b] += 1;
        }

        Array.Sort(connections);

        var result = 0L;
        var importances = Enumerable.Range(1, n);
        foreach (var (connection, importance) in connections.Zip(importances))
            result += connection * importance;

        return result;
    }
}