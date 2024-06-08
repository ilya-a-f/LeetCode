public class Solution
{
    public int[] CountRectangles(int[][] rectangles, int[][] points)
    {
        Array.Sort(rectangles, (a, b) => a[0] - b[0]);
        var dict = new Dictionary<int, List<int>>();

        foreach (var rectange in rectangles)
        {
            var length = rectange[0];
            var height = rectange[1];

            if (!dict.TryGetValue(height, out var lengths))
                lengths = dict[height] = [];

            lengths.Add(length);
        }

        var heights = dict.Keys.Order().ToArray();

        return Array.ConvertAll(points, point =>
        {
            var result = 0;
            var x = point[0];
            var y = point[1];
            var index = heights.LowerBound(y);

            for (var i = index; i < heights.Length; i++)
            {
                var height = heights[i];
                var lengths = dict[height];
                result += lengths.Count - lengths.LowerBound(x);
            }

            return result;
        });
    }
}

public static class Extensions
{
    public static int LowerBound(this IList<int> list, int target)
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