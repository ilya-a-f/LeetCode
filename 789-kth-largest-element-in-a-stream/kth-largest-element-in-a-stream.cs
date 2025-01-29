public class KthLargest
{
    int limit;
    PriorityQueue<int, int> queue;

    public KthLargest(int k, int[] nums)
    {
        limit = k;
        queue = new(limit + 1);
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