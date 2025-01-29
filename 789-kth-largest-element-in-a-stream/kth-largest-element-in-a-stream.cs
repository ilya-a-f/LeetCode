public class KthLargest
{
    int limit;
    PriorityQueue<int, int> queue = new();

    public KthLargest(int k, int[] nums)
    {
        limit = k;
        queue.EnqueueRange(nums.Select(n => (n, n)));
    }

    public int Add(int val)
    {
        queue.Enqueue(val, val);

        while (queue.Count > limit)
            queue.Dequeue();

        return queue.Peek();
    }
}