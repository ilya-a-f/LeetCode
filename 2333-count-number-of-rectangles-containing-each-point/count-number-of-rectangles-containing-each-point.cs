public class Solution
{
    public int[] CountRectangles(int[][] rectangles, int[][] points)
    {
        Array.Sort(rectangles, (a, b) => a[0] - b[0]);
        var rects = new Dictionary<int, IList<int>>();

        foreach (var rect in rectangles)
        {
            var length = rect[0];
            var height = rect[1];

            if (!rects.TryGetValue(height, out var lengths))
                lengths = rects[height] = [];

            lengths.Add(length);
        }

        return Array.ConvertAll(points, point =>
        {
            var result = 0;

            foreach (var (height, lens) in rects)
                if (height >= point[1])
                    result += lens.Count - lens.BinarySearch(point[0]);

            return result;
        });
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, T target)
        where T : IComparisonOperators<T, T, bool>
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid] >= target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}