public class Solution
{
    public int ConnectSticks(int[] sticks)
    {
        var result = 0;
        var items = sticks.Select(s => (s, s));
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(items);

        while (queue.Count > 1)
        {
            var stick1 = queue.Dequeue();
            var stick2 = queue.Dequeue();
            var stick = stick1 + stick2;
            queue.Enqueue(stick, stick);
            result += stick;
        }

        return result;
    }
}