public class KthLargest
{
    int k;
    PriorityQueue<int, int> queue = new();

    public KthLargest(int k, int[] nums)
    {
        this.k = k;
        queue.EnqueueRange(nums.OrderDescending().Take(k).Select(n => (n, n)));
        queue.Enqueue(int.MinValue, int.MinValue);

        while (queue.Count > k)
            queue.Dequeue();
    }

    public int Add(int val)
    {
        queue.EnqueueDequeue(val, val);
        return queue.Peek();
    }
}