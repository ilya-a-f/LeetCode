public class Solution
{
    public int MaxPointsInsideSquare(int[][] points, string s)
    {
        var left = 0;
        var right = int.MaxValue;
        var tags = new HashSet<char>();

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CountPointsInsideSquare(mid) >= 0)
                left = mid + 1;
            else
                right = mid;
        }

        var result = CountPointsInsideSquare(left - 1);
        return result != int.MinValue ? result : 0;

        int CountPointsInsideSquare(int length)
        {
            tags.Clear();

            for (var i = 0; i < points.Length; i++)
            {
                if (Math.Abs(points[i][0]) > length ||
                    Math.Abs(points[i][1]) > length)
                    continue;

                if (!tags.Add(s[i]))
                    return int.MinValue;
            }

            return tags.Count;
        }
    }
}