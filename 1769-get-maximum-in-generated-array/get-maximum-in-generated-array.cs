public class Solution
{
    public int GetMaximumGenerated(int n) => Generate().Take(n + 1).Max();

    public IEnumerable<int> Generate()
    {
        yield return 0;

        var queue = new Queue<int>([1]);

        while (queue.TryDequeue(out var num))
        {
            yield return num;
            queue.Enqueue(num);
            queue.Enqueue(num + queue.Peek());
        }
    }
}