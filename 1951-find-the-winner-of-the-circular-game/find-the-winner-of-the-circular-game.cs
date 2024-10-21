public class Solution
{
    public int FindTheWinner(int n, int k)
    {
        var range = Enumerable.Range(1, n);
        var queue = new Queue<int>(range);

        while (n --> 1)
        {
            var skip = (k - 1) % queue.Count;

            while (skip --> 0)
                queue.Enqueue(queue.Dequeue());

            queue.Dequeue();
        }

        return queue.Dequeue();
    }
}