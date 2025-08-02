public class Solution
{
    public int[] CountServers(int n, int[][] logs, int x, int[] queries)
    {
        var requests = logs.OrderBy(l => l[1]).ToArray();
        var activeServers = new Dictionary<int, int>();
        var result = new int[queries.Length];
        var (start, end) = (0, 0);

        foreach (var (i, query) in queries.Index().OrderBy(i => i.Item))
        {
            // add new requests
            while (start < requests.Length && requests[start][1] <= query)
            {
                var server = requests[start++][0];
                activeServers.TryAdd(server, 0);
                activeServers[server] += 1;
            }

            // remove old requests
            while (end < requests.Length && requests[end][1] < query - x)
            {
                var server = requests[end++][0];
                if (--activeServers[server] == 0)
                    activeServers.Remove(server);
            }

            result[i] = n - activeServers.Count;
        }

        return result;
    }
}