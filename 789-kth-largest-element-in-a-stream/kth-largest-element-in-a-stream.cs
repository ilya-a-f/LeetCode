public class KthLargest
{
    int k;
    PriorityQueue<int, int> queue = new();

    public KthLargest(int k, int[] nums)
    {
        this.k = k;
        queue.EnsureCapacity(k + 1);
        Array.ForEach(nums, AddInternal);
    }

    public int Add(int val)
    {
        AddInternal(val);
        return queue.Peek();
    }

    private void AddInternal(int val)
    {
        if (queue.Count < k)
            queue.Enqueue(val, val);
        else
            queue.EnqueueDequeue(val, val);
    }
}