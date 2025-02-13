public class Solution
{
    public int MinOperations(int[] nums, int k)
    {
        var operations = 0;
        var heap = new MinHeap<int>(nums);

        while (heap.TryDequeue(out var x) && x < k)
        {
            operations += 1;

            if (heap.TryDequeue(out var y) && (2L * x + y < k))
                heap.Enqueue(2 * x + y);
        }

        return operations;
    }
}

public class MinHeap<T>
{
    private PriorityQueue<T, T> queue = new();

    public MinHeap() { }

    public MinHeap(IEnumerable<T> source) =>
        queue.EnqueueRange(source.Select(n => (n, n)));

    public void Enqueue(T value) =>
        queue.Enqueue(value, value);
    
    public bool TryDequeue(out T value) =>
        queue.TryDequeue(out value, out _);
}