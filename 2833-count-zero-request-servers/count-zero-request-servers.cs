public class Solution
{
    public int[] CountServers(int n, int[][] logs, int x, int[] queries)
    {
        Array.Sort(logs, (a, b) => a[1].CompareTo(b[1]));
        var activeServers = new Dictionary<int, int>();
        var result = new int[queries.Length];
        var (begLog, endLog) = (0, 0);

        foreach (var (i, time) in queries.Index().OrderBy(i => i.Item))
        {
            // add new requests
            while (endLog < logs.Length && logs[endLog][1] <= time)
            {
                var server = logs[endLog++][0];
                activeServers.TryAdd(server, 0);
                activeServers[server] += 1;
            }

            // remove old requests
            while (begLog < logs.Length && logs[begLog][1] < time - x)
            {
                var server = logs[begLog++][0];
                if (--activeServers[server] == 0)
                    activeServers.Remove(server);
            }

            result[i] = n - activeServers.Count;
        }

        return result;
    }
}