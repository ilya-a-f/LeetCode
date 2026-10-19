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
                queue.Enqueue(left, left++);

            if (left <= right)
                queue.Enqueue(right, right--);
        }

        while (k --> 0)
        {
            var index = queue.Dequeue();
            result += costs[index];

            {
                if (left <= right && index < left)
                    queue.Enqueue(left, left++);
                else if (left <= right && index >= left)
                    queue.Enqueue(right, right--);
            }
        }

        return result;
    }
}