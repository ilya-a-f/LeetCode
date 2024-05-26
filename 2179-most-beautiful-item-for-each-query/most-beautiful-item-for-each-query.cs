public class Solution
{
    public int[] MaximumBeauty(int[][] items, int[] queries)
    {
        var comparer = Comparer<int[]>.Create((x, y) =>
            (-x.Price(), x.Beauty()).CompareTo((-y.Price(), y.Beauty())));

        Array.Sort(items, comparer);

        for (var i = items.Length - 1; i > 0; i--)
        {
            items[i - 1].Beauty() = Math.Max(items[i].Beauty(), items[i - 1].Beauty());
        }

        return Array.ConvertAll(queries, query =>
        {
            var index = items.BinarySearch(item => item.Price() <= query);
            return index == items.Length ? 0 : items[index].Beauty();
        });
    }
}

public static class Extensions
{
    public static ref int Price(this int[] arr) => ref arr[0];

    public static ref int Beauty(this int[] arr) => ref arr[1];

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