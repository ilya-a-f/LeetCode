using Priority = (int soldiers, int index);

public class Solution
{
    public int[] KWeakestRows(int[][] mat, int k)
    {
        var comparer = Comparer<Priority>.Create((a, b) => b.CompareTo(a));
        var queue = new PriorityQueue<int, Priority>(k, comparer);

        for (var i = 0; i < mat.Length; i++)
        {
            var soldiers = GetNumberOfSoldiers(mat[i]);
            var priority = (soldiers, i);
            queue.Enqueue(i, priority);

            if (queue.Count > k)
                queue.Dequeue();
        }

        var result = new int[k];
        for (var i = k - 1; i >= 0; i--)
            result[i] = queue.Dequeue();

        return result;
    }

    public int GetNumberOfSoldiers(int[] row)
    {
        var left = 0;
        var right = row.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (row[mid] == 0)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}