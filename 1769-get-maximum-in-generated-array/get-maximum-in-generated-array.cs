public class Solution
{
    public int GetMaximumGenerated(int n) => Generate().Take(n + 1).Max();

    public IEnumerable<int> Generate()
    {
        yield return 0;

        var queue = new Queue<int>();
        var num = 1;

        while (true)
        {
            yield return num;

            queue.Enqueue(num);
            queue.Enqueue(num + queue.Peek());
            num = queue.Dequeue();
        }
    }
}