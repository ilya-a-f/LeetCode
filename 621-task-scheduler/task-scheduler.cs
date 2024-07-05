public class Solution
{
    record struct Task(char Name, int Count);

    public int LeastInterval(char[] tasks, int n)
    {
        var available = new PriorityQueue<Task, int>();
        var suspended = new PriorityQueue<Task, int>();

        foreach (var group in tasks.GroupBy(name => name))
        {
            var task = new Task(group.Key, group.Count());
            available.Enqueue(task, -task.Count);
        }

        var interval = 0;

        while (available.Count > 0 || suspended.Count > 0)
        {
            if (available.Count == 0)
                suspended.TryPeek(out _, out interval);

            while (suspended.TryPeek(out _, out var untill) && untill == interval)
            {
                var suspTask = suspended.Dequeue();
                available.Enqueue(suspTask, -suspTask.Count);
            }

            var task = available.Dequeue();
            task.Count -= 1;
            interval += 1;

            if (task.Count > 0)
                suspended.Enqueue(task, interval + n);
        }

        return interval;
    }
}