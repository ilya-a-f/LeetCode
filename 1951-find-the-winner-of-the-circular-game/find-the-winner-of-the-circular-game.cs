public class Solution
{
    public int FindTheWinner(int n, int k)
    {
        var friends = Enumerable.Range(1, n);
        var queue = new Queue<int>(friends);

        while (n --> 1)
        {
            for (var i = 1; i < k; i++)
                queue.Enqueue(queue.Dequeue());

            queue.Dequeue();
        }

        return queue.Dequeue();
    }
}