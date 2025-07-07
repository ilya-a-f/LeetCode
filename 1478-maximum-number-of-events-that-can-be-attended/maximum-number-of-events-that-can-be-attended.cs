public class Solution
{
    int Start(int[] e) => e[0];
    int End  (int[] e) => e[1];

    public int MaxEvents(int[][] events)
    {
        var result = 0;
        var lookup = events.ToLookup(e => Start(e));    
        var active = new PriorityQueue<int, int>();

        for (var i = 0; i <= 100_000; i++)
        {
            while (active.TryPeek(out var _, out var end1) && end1 < i)
                active.Dequeue();

            foreach (var e in lookup[i])
                active.Enqueue(Start(e), End(e));

            if (active.TryPeek(out var _, out var end2) && end2 >= i)
            {
                active.Dequeue();
                result += 1;
            }
        }
    
        return result;
    }
}