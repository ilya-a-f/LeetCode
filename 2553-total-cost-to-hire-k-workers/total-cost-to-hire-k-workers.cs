public class Solution
{
    public long TotalCost(int[] costs, int k, int candidates)
    {
        var left = 0;
        var right = costs.Length - 1;
        var result = 0L;

        var comparer = Comparer<int>.Create((a, b) =>
            costs[a] - costs[b] == 0 ? a - b :
            costs[a] - costs[b]);

        var pool = new PriorityQueue<int, int>(comparer);

        while (candidates --> 0)
        {
            if (left <= right)
                pool.Enqueue(right, right--);

            if (left <= right)
                pool.Enqueue(left, left++);
        }

        while (k --> 0)
        {
            var index = pool.Dequeue();

            if (left <= right && index > right)
                pool.Enqueue(right, right--);

            if (left <= right && index < left)
                pool.Enqueue(left, left++);

            result += costs[index];
        }

        return result;
    }
}