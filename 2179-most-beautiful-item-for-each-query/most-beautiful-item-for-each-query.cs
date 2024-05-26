public class Solution
{
    public int[] MaximumBeauty(int[][] itemsss, int[] queries)
    {
        var items = itemsss
            .OrderByDescending(item => item[0])
            .ThenBy(item => item[1])
            .ToList();

        for (var i = items.Count - 1; i > 0; i--)
        {
            items[i - 1][1] = Math.Max(items[i][1], items[i - 1][1]);
        }
       
        return Array.ConvertAll(queries, query =>
        {
            var index = BinarySearch(items, item => item[0] <= query);
            return index == items.Count ? 0 : items[index][1];
        });
    }

    public int BinarySearch<T>(IList<T> items, Predicate<T> predicate)
    {
        var left = 0;
        var right = items.Count;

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