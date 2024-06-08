public class Solution
{
    public int[] CountRectangles(int[][] rectangles, int[][] points)
    {
        var rects = new Dictionary<int, List<int>>();

        foreach (var rect in rectangles)
        {
            if (!rects.ContainsKey(rect[1]))
                rects[rect[1]] = new();
        
            rects[rect[1]].Add(rect[0]);
        }

        foreach (var (_, lens) in rects)
        {
            lens.Sort();
        }

        var result = new int[points.Length];

        for (var i = 0; i < points.Length; i++)
        {
            var point = points[i];

            for (var h = point[1]; h <= 100; h++)
                if (rects.ContainsKey(h))
                    result[i] += rects[h].Count - BinarySearch(rects[h], point[0]);
        }

        return result;

        int BinarySearch(IList<int> list, int target)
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
}