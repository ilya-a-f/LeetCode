public class Solution
{
    public int MaxPointsInsideSquare(int[][] points, string s)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (CountPoints(mid) >= 0)
                left = mid + 1;
            else
                right = mid;
        }

        var result = CountPoints(left - 1);
        return Math.Max(result, 0);

        int CountPoints(int len)
        {
            var tags = new HashSet<char>();

            for (var i = 0; i < points.Length; i++)
            {
                if (Math.Abs(points[i][0]) > len ||
                    Math.Abs(points[i][1]) > len)
                    continue;

                if (!tags.Add(s[i]))
                    return int.MinValue;
            }

            return tags.Count;
        }
    }
}