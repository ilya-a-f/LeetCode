public class Solution
{
    public int SmallestChair(int[][] times, int targetFriend)
    {
        var used = new PriorityQueue<int, int>();
        var free = new PriorityQueue<int, int>();

        var targetArrival = times[targetFriend][0];
        var order = times.Where(t => t[0] <= targetArrival).OrderBy(t => t[0]);

        foreach (var time in order)
        {
            var arrival = time[0];
            var leaving = time[1];

            while (used.TryPeek(out var _, out var until) && until <= arrival)
            {
                var chair = used.Dequeue();
                free.Enqueue(chair, chair);
            }

            var smallest = free.Count > 0 ? free.Dequeue() : used.Count;
            used.Enqueue(smallest, leaving);

            if (arrival == targetArrival)
                return smallest;
        }

        throw new Exception("Unreachable code");
    }
}