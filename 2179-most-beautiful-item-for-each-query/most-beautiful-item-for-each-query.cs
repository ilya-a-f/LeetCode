public class Solution
{
    public int[] MaximumBeauty(int[][] items, int[] queries)
    {
        var list = items
            .OrderByDescending(item => item[0])
            .ThenBy(item => item[1])
            .ToList();

        for (var i = list.Count - 1; i > 0; i--)
        {
            list[i - 1][1] = Math.Max(list[i][1], list[i - 1][1]);
        }
       
        return Array.ConvertAll(queries, query =>
        {
            var predicate = (int[] item) => item[0] <= query;
            var index = list.BinarySearch(predicate);
            return index == list.Count ? 0 : list[index][1];
        });
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, Func<T, bool> predicate)
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(list[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}