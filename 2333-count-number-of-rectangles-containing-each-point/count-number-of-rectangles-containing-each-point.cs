public class Solution
{
    public int[] CountRectangles(int[][] rectangles, int[][] points)
    {
        Array.Sort(rectangles, (a, b) => b[1] - a[1]);
        var rects = new Dictionary<int, List<int>>();

        foreach (var rect in rectangles)
        {
            var length = rect[0];
            var height = rect[1];

            if (!rects.TryGetValue(height, out var lengths))
                lengths = rects[height] = new();
            lengths.Add(length);
        }

        foreach (var (_, lens) in rects)
        {
            lens.Sort();
            lens.Reverse();
        }

        return Array.ConvertAll(points, point =>
        {
            var result = 0;

            foreach (var (height, lens) in rects)
                if (height >= point[1])
                    result += lens.BinarySearch(len => len < point[0]);

            return result;
        });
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