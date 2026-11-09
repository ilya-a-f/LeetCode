public class Solution
{
    public IList<int> BusiestServers(int k, int[] arrival, int[] load)
    {
        var maxRequests = 0;
        var requests = new int[k];
        var result = new List<int>();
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

            if (maxRequests < requests[server])
            {
                maxRequests = requests[server];
                result.Clear();
            }

            if (maxRequests == requests[server])
                result.Add(server);
        }

        return result;
    }
}