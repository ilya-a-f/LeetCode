public class Solution
{
    public long TotalCost(int[] costs, int k, int candidates)
    {
        var left = 0;
        var right = costs.Length - 1;
        var result = 0L;

        var comparer = Comparer<int>.Create((i, j) =>
            costs[i] - costs[j] == 0 ? i - j :
            costs[i] - costs[j]);

        var heap = new PriorityQueue<int, int>(comparer);

        while (candidates --> 0)
        {
            if (left <= right)
                heap.Enqueue(right, right--);

            if (left <= right)
                heap.Enqueue(left, left++);
        }

        while (k --> 0)
        {
            var worker = heap.Dequeue();

            if (left <= right && worker > right)
                heap.Enqueue(right, right--);

            if (left <= right && worker < left)
                heap.Enqueue(left, left++);

            result += costs[worker];
        }

        return result;
    }
}