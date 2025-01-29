public class KthLargest
{
    int k;
    PriorityQueue<int, int> queue = new();

    public KthLargest(int k, int[] nums)
    {
        this.k = k;
        this.queue.EnsureCapacity(k + 10);

        foreach (var num in nums)
            Add(num);
    }

    public int Add(int val)
    {
        queue.Enqueue(val, val);

        if (queue.Count > k)
            queue.Dequeue();

        return queue.Peek();
    }
}