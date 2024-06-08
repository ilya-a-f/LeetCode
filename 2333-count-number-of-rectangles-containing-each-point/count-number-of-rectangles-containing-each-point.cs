public class Solution
{
    record struct Rect(int Height) : IComparable<Rect>
    {
        public IList<int> Lengths = new List<int>();
        public int CompareTo(Rect other) => Height.CompareTo(other.Height);
    }

    public int[] CountRectangles(int[][] rectangles, int[][] points)
    {
        Array.Sort(rectangles, (a, b) => a[0] - b[0]);
        var dict = new Dictionary<int, Rect>();

        foreach (var rectange in rectangles)
        {
            var length = rectange[0];
            var height = rectange[1];

            if (!dict.TryGetValue(height, out var rect))
                rect = dict[height] = new Rect(height);

            rect.Lengths.Add(length);
        }

        var rects = dict.Values.ToArray();
        Array.Sort(rects, (a, b) => a.Height - b.Height);

        return Array.ConvertAll(points, point =>
        {
            var result = 0;
            var index = rects.BinarySearch(new Rect(point[1]));

            for (var i = index; i < rects.Length; i++)
            {
                var lengths = rects[i].Lengths;
                result += lengths.Count - lengths.BinarySearch(point[0]);
            }

            return result;
        });
    }
}

public static class Extensions
{
    public static int BinarySearch<T>(this IList<T> list, T target)
        where T : IComparable<T>
    {
        var left = 0;
        var right = list.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (list[mid].CompareTo(target) >= 0)
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}