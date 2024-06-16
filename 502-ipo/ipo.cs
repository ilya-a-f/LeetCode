public class Solution
{
    public int FindMaximizedCapital(int k, int w, int[] profits, int[] capital)
    {
        Array.Sort(capital, profits);

        var i = 0;
        var availableProjects = new MaxHeap<int>();

        while (k --> 0)
        {
            for (; i < capital.Length && capital[i] <= w; i++)
                availableProjects.Enqueue(profits[i]);

            if (!availableProjects.TryDequeue(out var profit))
                break;

            w += profit;
        }

        return w;
    }
}

public class MaxHeap<T> : PriorityQueue<T, T> where T: IComparable<T>
{
    public MaxHeap() : base(comparer) { }

    public void Enqueue(T item) => base.Enqueue(item, item);

    public bool TryDequeue(out T item) => base.TryDequeue(out item, out _);

    static IComparer<T> comparer = Comparer<T>.Create((a, b) => b.CompareTo(a));
}