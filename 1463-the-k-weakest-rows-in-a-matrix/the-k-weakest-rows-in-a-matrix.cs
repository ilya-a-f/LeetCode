public class Solution
{
    public int[] KWeakestRows(int[][] mat, int k)
    {
        var comparer = Comparer<(int, int)>.Create((a, b) => b.CompareTo(a));
        var queue = new PriorityQueue<int, (int, int)>(k, comparer);

        for (var i = 0; i < mat.Length; i++)
        {
            var soldiers = BinarySearch(mat[i]);
            queue.Enqueue(i, (soldiers, i));

            if (queue.Count > k)
                queue.Dequeue();
        }

        var result = new int[k];        
        for (var i = k - 1; i >= 0; i--)
            result[i] = queue.Dequeue();

        return result;
    }


    public int BinarySearch(int[] row)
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