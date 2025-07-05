using Event = int[];

public class Solution
{
    IComparer<Event> EventComparer =
        Comparer<Event>.Create((a, b) =>
            a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);

    int Start(Event e) => e[0];
    int End  (Event e) => e[1];
    int Value(Event e) => e[2];

    public int MaxTwoEvents(int[][] events)
    {
        Array.Sort(events, EventComparer);

        var result = 0;
        var maxEnded = 0;
        var queue = new PriorityQueue<Event, int>();

        foreach (var curr in events)
        {
            while (queue.TryPeek(out _, out var end) && end < Start(curr))
            {
                var ended = queue.Dequeue();
                maxEnded = Math.Max(Value(ended), maxEnded);
            }

            var value = maxEnded + Value(curr);
            result = Math.Max(result, value);
            queue.Enqueue(curr, End(curr));
        }

        return result;
    }
}