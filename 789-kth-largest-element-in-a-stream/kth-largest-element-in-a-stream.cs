public class KthLargest
{
    PriorityQueue<int, int> queue = new();

    public KthLargest(int k, int[] nums)
    {
        queue.EnsureCapacity(k + 1);

        for (var i = 0; i < k; i++)
            queue.Enqueue(int.MinValue, int.MinValue);

        foreach (var num in nums)
            Add(num);
    }

    public int Add(int val)
    {
        queue.EnqueueDequeue(val, val);
        return queue.Peek();
    }
}