public class Solution
{
    record struct Task(char Name, int Count);

    public int LeastInterval(char[] tasks, int n)
    {
        var available = new PriorityQueue<Task, int>();
        var postponed = new PriorityQueue<Task, int>();

        foreach (var group in tasks.GroupBy(name => name))
        {
            var task = new Task(group.Key, group.Count());
            available.Enqueue(task, -task.Count);
        }

        var interval = 0;

        while (available.Count > 0 || postponed.Count > 0)
        {
            if (available.Count == 0)
                postponed.TryPeek(out _, out interval);

            while (postponed.TryPeek(out _, out var untill) && untill == interval)
            {
                var postTask = postponed.Dequeue();
                available.Enqueue(postTask, -postTask.Count);
            }

            var task = available.Dequeue();
            task.Count -= 1;
            interval += 1;

            if (task.Count > 0)
                postponed.Enqueue(task, interval + n);
        }

        return interval;
    }
}