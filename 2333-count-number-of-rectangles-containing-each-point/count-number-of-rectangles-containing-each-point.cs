public class Solution
{
    public int[] CountRectangles(int[][] rectangles, int[][] points)
    {
        var rects = rectangles
            .GroupBy(r => r[1], r => r[0])
            .ToDictionary(g => g.Key, g => g.Order().ToList());

        var query =
            from point in points
            let containing =
                from rect in rects
                where rect.Key >= point[1]
                let lens = rect.Value
                select lens.Count - lens.BinarySearch(len => len >= point[0])
            select containing.Sum();

        return query.ToArray();
    }
}

public static class Extensions
{
    public static int BinarySearch(this IList<int> list, Predicate<int> predicate)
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