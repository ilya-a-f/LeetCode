public class Solution
{
    public int FillCups(int[] amount)
    {
        var result = 0;
        var comparer = Comparer<int>.Create((a, b) => b - a);
        var queue = new PriorityQueue<int, int>(comparer);
        queue.EnqueueRange(amount.Where(a => a > 0).Select(a => (a, a)));

        Console.WriteLine(queue.Count);

        while (queue.Count >= 2)
        {
            result = result + 1;
            var a1 = queue.Dequeue();
            var a2 = queue.Dequeue();
            if (--a1 > 0) queue.Enqueue(a1, a1);
            if (--a2 > 0) queue.Enqueue(a2, a2);
        }

        queue.TryDequeue(out var rest, out _);
        return result + rest;
    }
}