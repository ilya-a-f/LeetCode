public class KthLargest
{
    PriorityQueue<int, int> queue = new();

    public KthLargest(int k, int[] nums)
    {
        queue.EnsureCapacity(k + 1);
        var init = Enumerable.Repeat(int.MinValue, k);
        queue.EnqueueRange(init, int.MinValue);

        foreach (var num in nums)
            Add(num);
    }

    public int Add(int val)
    {
        queue.EnqueueDequeue(val, val);
        return queue.Peek();
    }
}