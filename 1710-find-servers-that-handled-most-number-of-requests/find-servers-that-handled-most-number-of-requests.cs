public class Solution
{
    public IList<int> BusiestServers(int k, int[] arrival, int[] load)
    {
        var requests = new int[k];
        var servers = Enumerable.Range(0, k);
        var freeServers = new SortedSet<int>(servers);
        var busyServers = new PriorityQueue<int, int>();

        for (var i = 0; i < arrival.Length; i++)
        {
            var time = arrival[i];

            while (busyServers.TryPeek(out _, out var end) && end <= time)
                freeServers.Add(busyServers.Dequeue());

            if (freeServers.Count == 0)
                continue;

            var target = i % k;
            var server = freeServers.GetViewBetween(target, int.MaxValue).Min;
            if (!freeServers.Contains(server))
                server = freeServers.Min;

            requests[server] += 1;
            freeServers.Remove(server);
            busyServers.Enqueue(server, time + load[i]);
        }

        var maxRequests = requests.Max();
        var result = new List<int>();

        for (var server = 0; server < k; server++)
        {
            if (requests[server] == maxRequests)
                result.Add(server);
        }

        return result;
    }
}