public class Solution
{
    record struct Task(char Name, int Count);

    public int LeastInterval(char[] tasks, int n)
    {
        var available = new PriorityQueue<Task, int>();
        var postponed = new PriorityQueue<Task, int>();

        var items = tasks.GroupBy(t => t, (t, g) => new Task(t, g.Count()));
        postponed.EnqueueRange(items, 0);

        var time = 0;

        while (available.Count > 0 || postponed.Count > 0)
        {
            //Console.WriteLine($"time={time} avail={available.Count} post={postponed.Count}");

            if (available.Count == 0)
                postponed.TryPeek(out _, out time);
            
            while (postponed.TryPeek(out _, out var untill) && untill == time)
            {
                var postTask = postponed.Dequeue();
                available.Enqueue(postTask, -postTask.Count);
            }

            //Console.WriteLine("TIME=" + time);
            //Console.WriteLine("AVAIL=" + string.Join(",", available.UnorderedItems));
            //Console.WriteLine("POSTP=" + string.Join(",", postponed.UnorderedItems));

            var task = available.Dequeue();
            //Console.WriteLine($"TASK={task}");
            task.Count -= 1;
            time += 1;

            if (task.Count > 0)
                postponed.Enqueue(task, time + n);        
        }

        return time;
    }
}