public class Solution
{
    public int[] CountServers(int n, int[][] logs, int x, int[] queries)
    {
        var keys = Enumerable.Range(0, queries.Length).ToArray();
        var servers = new Dictionary<int, int>();
        var (begLog, endLog) = (0, 0);

        Array.Sort(logs, (a, b) => a[1] - b[1]);
        Array.Sort(queries, keys);

        var result = Array.ConvertAll(queries, time =>
        {
            // add new requests
            while (endLog < logs.Length && logs[endLog][1] <= time)
            {
                var server = logs[endLog++][0];
                servers.TryAdd(server, 0);
                servers[server] += 1;
            }

            // remove old requests
            while (begLog < logs.Length && logs[begLog][1] < time - x)
            {
                var server = logs[begLog++][0];
                if (--servers[server] == 0)
                    servers.Remove(server);
            }

            return n - servers.Count;
        });

        Array.Sort(keys, result);
        return result;
    }
}