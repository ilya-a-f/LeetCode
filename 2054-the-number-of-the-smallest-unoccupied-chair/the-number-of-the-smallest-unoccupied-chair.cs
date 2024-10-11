public class Solution
{
    public int SmallestChair(int[][] times, int targetFriend)
    {
        var comparer = Comparer<int[]>.Create((a, b) => a[0] - b[0]);
        var friends = Enumerable.Range(0, times.Length).ToArray();
        Array.Sort(times, friends, comparer);

        var used = new PriorityQueue<int, int>();
        var free = new PriorityQueue<int, int>();

        foreach (var (friend, time) in friends.Zip(times))
        {
            var arrival = time[0];
            var leaving = time[1];

            while (used.TryPeek(out var _, out var until) && until <= arrival)
            {
                var chair = used.Dequeue();
                free.Enqueue(chair, chair);
            }

            var sitOnChair = free.Count > 0 ? free.Dequeue() : used.Count;
            used.Enqueue(sitOnChair, leaving);

            if (friend == targetFriend)
                return sitOnChair;
        }

        throw new Exception("Unreachable code");
    }
}