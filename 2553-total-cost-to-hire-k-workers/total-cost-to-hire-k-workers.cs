public class Solution
{
    public long TotalCost(int[] costs, int k, int candidates)
    {
        var left = 0;
        var right = costs.Length - 1;
        var result = 0L;

        var comparer = Comparer<int>.Create((a, b) =>
            costs[a] != costs[b] ?
            costs[a] -  costs[b] : a - b);

        var queue = new PriorityQueue<int, int>(comparer);

        while (candidates --> 0)
        {
            if (left <= right)
                queue.Enqueue(right, right--);

            if (left <= right)
                queue.Enqueue(left, left++);
        }

        while (k --> 0)
        {
            var index = queue.Dequeue();

            if (left <= right && index > right)
                queue.Enqueue(right, right--);

            if (left <= right && index < left)
                queue.Enqueue(left, left++);

            result += costs[index];
        }

        return result;
    }
}