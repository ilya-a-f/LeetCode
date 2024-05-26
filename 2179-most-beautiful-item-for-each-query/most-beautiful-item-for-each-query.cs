public class Solution
{
    public int[] MaximumBeauty(int[][] items, int[] queries)
    {
        var comparer = Comparer<int[]>.Create((x, y) =>
            x[0] != y[0] ? y[0] - x[0] : x[1] - y[1]);

        Array.Sort(items, comparer);

        for (var i = items.Length - 1; i > 0; i--)
        {
            items[i - 1][1] = Math.Max(items[i][1], items[i - 1][1]);
        }
       
        return Array.ConvertAll(queries, query =>
        {
            var index = BinarySearch(items, item => item[0] <= query);
            return index == items.Length ? 0 : items[index][1];
        });
    }

    public int BinarySearch<T>(T[] items, Predicate<T> predicate)
    {
        var left = 0;
        var right = items.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(items[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}