public class Solution
{
    public int[] CountRectangles(int[][] rectangles, int[][] points)
    {
        var rects = new Dictionary<int, List<int>>();

        foreach (var rect in rectangles)
        {
            rects.TryAdd(rect[1], new());
            rects[rect[1]].Add(rect[0]);
        }

        foreach (var (_, lens) in rects)
        {
            lens.Sort((a, b) => b.CompareTo(a));
        }

        return Array.ConvertAll(points, point =>
        {
            var result = 0;

            foreach (var (height, lens) in rects)
                if (height >= point[1])
                    result += BinarySearch(lens, point[0]);

            return result;
        });

        int BinarySearch(IList<int> list, int target)
        {
            var left = 0;
            var right = list.Count;

            while (left < right)
            {
                var mid = left + (right - left) / 2;

                if (list[mid] < target)
                    right = mid;
                else
                    left = mid + 1;
            }

            return left;
        }
    }
}