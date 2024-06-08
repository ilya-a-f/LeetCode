public class Solution
{
    public int[] CountRectangles(int[][] rectangles, int[][] points)
    {
        var rects = rectangles
            .GroupBy(r => r[1], r => r[0])
            .ToDictionary(g => g.Key, g => g.OrderDescending().ToList());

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