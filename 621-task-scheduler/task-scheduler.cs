public class Solution
{
    record struct Task(char Name, int Count);

    public int LeastInterval(char[] tasks, int n)
    {
        var available = new PriorityQueue<Task, int>();
        var postponed = new PriorityQueue<Task, int>();

        var items = tasks.GroupBy(t => t, (t, g) => new Task(t, g.Count()));
        foreach (var item in items)
            available.Enqueue(item, -item.Count);

        var time = 0;

        while (available.Count > 0 || postponed.Count > 0)
        {
            if (available.Count == 0)
                postponed.TryPeek(out _, out time);

            while (postponed.TryPeek(out _, out var untill) && untill == time)
            {
                var availTask = postponed.Dequeue();
                available.Enqueue(availTask, -availTask.Count);
            }

            var task = available.Dequeue();
            task.Count -= 1;
            time += 1;

            if (task.Count > 0)
                postponed.Enqueue(task, time + n);
        }

        return time;
    }
}