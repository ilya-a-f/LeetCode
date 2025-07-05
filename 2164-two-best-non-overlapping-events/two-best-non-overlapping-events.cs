public class Solution
{
    public int MaxTwoEvents(int[][] events)
    {
        var result = 0;
        var maxPrev = 0;
        var queue = new PriorityQueue<int[], int>();
        Array.Sort(events, Comparer);

        foreach (var curr in events)
        {
            while (queue.TryPeek(out var peek, out _) && EndOf(peek) < StartOf(curr))
            {
                maxPrev = Math.Max(maxPrev, ValueOf(peek));
                queue.Dequeue();
            }

            result = Math.Max(result, ValueOf(curr) + maxPrev);
            queue.Enqueue(curr, EndOf(curr));
        }

        return result;
    }

    static IComparer<int[]> Comparer =
        Comparer<int[]>.Create((a, b) =>
            a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);
    
    static int StartOf(int[] ev) => ev[0];
    static int EndOf  (int[] ev) => ev[1];
    static int ValueOf(int[] ev) => ev[2];
}
