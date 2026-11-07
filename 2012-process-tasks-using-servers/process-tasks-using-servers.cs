public class Solution
{
    public int[] AssignTasks(int[] servers, int[] tasks)
    {
        var m = tasks.Length;
        var n = servers.Length;
        var taskQueue = new Queue<int>();
        var ans = new int[m];

        var serverComparer = Comparer<int>.Create((a, b) =>
            servers[a] != servers[b] ? servers[a] - servers[b] : a - b);

        var freeServers = new PriorityQueue<int, int>(serverComparer);
        var busyServers = new PriorityQueue<int, int>();

        for (var i = 0; i < n; i++)
        {
            freeServers.Enqueue(i, i);
        }

        for (var j = 0; j < m; j++)
        {
            while (busyServers.TryPeek(out _, out var time) && time <= j)
            {
                var server = busyServers.Dequeue();
                freeServers.Enqueue(server, server);
            }

            if (j < m)
                taskQueue.Enqueue(j);

            while (taskQueue.Count > 0 && freeServers.Count > 0)
            {
                var task = taskQueue.Dequeue();
                var server = freeServers.Dequeue();
                busyServers.Enqueue(server, j + tasks[task]);
                ans[task] = server;
            }
        }

        while (taskQueue.Count > 0)
        {
            busyServers.TryPeek(out _, out var time);

            while (busyServers.TryPeek(out _, out var end) && end <= time)
            {
                var server = busyServers.Dequeue();
                freeServers.Enqueue(server, server);
            }

            while (taskQueue.Count > 0 && freeServers.Count > 0)
            {
                var task = taskQueue.Dequeue();
                var server = freeServers.Dequeue();
                busyServers.Enqueue(server, time + tasks[task]);
                ans[task] = server;
            }
            // busyServers.TryDequeue(out var server, out var time);
            // busyServers.Enqueue(server, time + tasks[task]);
            // ans[task] = server;
        }

        return ans;
    }
}