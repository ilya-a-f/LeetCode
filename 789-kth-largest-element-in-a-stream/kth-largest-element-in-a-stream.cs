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
        if (queue.Count < limit)
            queue.Enqueue(val, val);
        else if (val > queue.Peek())
            queue.DequeueEnqueue(val, val);

        return queue.Peek();
    }
}