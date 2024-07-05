public class Solution
{
    record struct Task(char Name, int Count);

    public int LeastInterval(char[] tasks, int n)
    {
        var available = new PriorityQueue<Task, int>();
        var postponed = new PriorityQueue<Task, int>();

        var dict = new Dictionary<char, int>();
        foreach (var task in tasks)
        {
            dict.TryAdd(task, 0);
            dict[task] += 1;
        }

        foreach (var (name, count) in dict)
            available.Enqueue(new Task(name, count), -count);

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