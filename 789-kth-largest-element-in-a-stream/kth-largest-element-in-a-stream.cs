public class KthLargest
{
    int limit;
    PriorityQueue<int, int> queue = new();

    public KthLargest(int k, int[] nums)
    {
        limit = k;
        queue.EnsureCapacity(k + 1);
        Array.ForEach(nums, num => Add(num));
    }

    public int Add(int val)
    {
        if (queue.Count < limit || val > queue.Peek())
            queue.Enqueue(val, val);

        if (queue.Count > limit)
            queue.Dequeue();

        return queue.Peek();
    }
}