public class Solution
{
    public int FillCups(int[] amount)
    {
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(amount.Where(a => a != 0).Select(a => (a, -a)));
        var time = 0;

        while (queue.Count > 1)
        {
            time += 1;

            var a1 = queue.Dequeue();
            var a2 = queue.Dequeue();

            Enqueue(a1);
            Enqueue(a2);

            void Enqueue(int a)
            {
                if (a - 1 > 0)
                    queue.Enqueue(a - 1, 1 - a);
            }
        }

        queue.TryDequeue(out var rest, out _);
        return time + rest;
    }
}