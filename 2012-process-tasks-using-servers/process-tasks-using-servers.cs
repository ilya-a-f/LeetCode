public class Solution
{
    public int[] AssignTasks(int[] servers, int[] tasks)
    {
        var m = tasks.Length;
        var n = servers.Length;
        var result = new int[m];
        var taskQueue = new Queue<int>(m);

        var serverComparer = Comparer<int>.Create((a, b) =>
            servers[a] != servers[b] ? servers[a] - servers[b] : a - b);

        var freeServers = new PriorityQueue<int, int>(n, serverComparer);
        var busyServers = new PriorityQueue<int, long>(n);

        for (var i = 0; i < n; i++)
            freeServers.Enqueue(i, i);

        for (var j = 0; j < m; j++)
        {
            taskQueue.Enqueue(j);
            ScheduleTasks(j);
        }

        while (taskQueue.Count > 0)
        {
            busyServers.TryPeek(out _, out var time);
            ScheduleTasks(time);
        }

        return result;

        void ScheduleTasks(long time)
        {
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
                result[task] = server;
            }
        }
    }
}