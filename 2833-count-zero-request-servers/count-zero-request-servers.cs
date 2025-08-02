public class Solution
{
    public int[] CountServers(int n, int[][] logs, int x, int[] queries)
    {
        var keys = Enumerable.Range(0, queries.Length).ToArray();
        var requests = new PriorityQueue<int, int>();
        var active = new PriorityQueue<int, int>();
        var servers = new Dictionary<int, int>();
        var result = new int[queries.Length];

        requests.EnqueueRange(logs.Select(l => (l[0], l[1])));
        Array.Sort(queries, keys);

        for (var i = 0; i < queries.Length; i++)
        {
            var begTime = queries[i] - x;
            var endTime = queries[i];

            while (requests.TryPeek(out _, out var time) && time <= endTime)
            {
                var server = requests.Dequeue();
                servers.TryAdd(server, 0);
                servers[server] += 1;
                active.Enqueue(server, time);
            }

            while (active.TryPeek(out _, out var time) && time < begTime)
            {
                var server = active.Dequeue();
                if (--servers[server] == 0)
                    servers.Remove(server);
            }

            result[i] = n - servers.Count;
        }

        Array.Sort(keys, result);
        return result;
    }
}