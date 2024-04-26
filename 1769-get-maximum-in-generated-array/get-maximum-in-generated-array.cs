public class Solution
{
    public int GetMaximumGenerated(int n) => Generate().Take(n + 1).Max();

    public IEnumerable<int> Generate()
    {
        yield return 0;

        var queue = new Queue<int>();
        queue.Enqueue(1);

        while (true)
        {
            var num = queue.Dequeue();
            yield return num;
            queue.Enqueue(num);
            queue.Enqueue(num + queue.Peek());
        }
    }
}