public class KthLargest
{
    int limit;
    PriorityQueue<int, int> queue;

    public KthLargest(int k, int[] nums)
    {
        limit = k;
        queue = new(nums.Select(n => (n, n)));
    }

    public int Add(int val)
    {
        queue.Enqueue(val, val);

        while (queue.Count > limit)
            queue.Dequeue();

        return queue.Peek();
    }
}