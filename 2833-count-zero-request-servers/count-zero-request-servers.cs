public class Solution
{
    public int[] CountServers(int n, int[][] logs, int x, int[] queries)
    {
        var requests = logs.OrderBy(log => log[1]).ToList();
        var activeServers = new Dictionary<int, int>();
        var result = new int[queries.Length];
        var (left, right) = (0, 0);

        foreach (var (i, query) in queries.Index().OrderBy(i => i.Item))
        {
            // add new requests
            while (right < requests.Count && requests[right][1] <= query)
            {
                var server = requests[right++][0];
                activeServers.TryAdd(server, 0);
                activeServers[server] += 1;
            }

            // remove old requests
            while (left < requests.Count && requests[left][1] < query - x)
            {
                var server = requests[left++][0];
                if (--activeServers[server] == 0)
                    activeServers.Remove(server);
            }

            result[i] = n - activeServers.Count;
        }

        return result;
    }
}