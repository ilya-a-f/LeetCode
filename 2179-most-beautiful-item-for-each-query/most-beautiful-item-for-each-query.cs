public class Solution
{
    public int[] MaximumBeauty(int[][] items, int[] queries)
    {
        IList<int[]> list = items
            .OrderByDescending(item => item[0])
            .ThenBy(item => item[1])
            .Append([0, 0])
            .ToList();

        var maxBeauty = int.MinValue;
        foreach (var item in list.Reverse())
            maxBeauty = item[1] = Math.Max(maxBeauty, item[1]);

        return Array.ConvertAll(queries, query =>
        {
            var index = list.BinarySearch(item => item[0] <= query);
            return list[index][1];
        });
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, Predicate<T> predicate)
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