public class Solution
{
    public int MaxPointsInsideSquare(int[][] points, string s)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (IsValidSquare(points, s, mid, out var _))
                left = mid + 1;
            else
                right = mid;
        }

        IsValidSquare(points, s, left - 1, out var result);
        return result;
    }

    public bool IsValidSquare(int[][] points, string s, int len, out int count)
    {
        var tags = new HashSet<char>();
        count = 0;

        for (var i = 0; i < points.Length; i++)
        {
            if (Math.Abs(points[i][0]) > len ||
                Math.Abs(points[i][1]) > len)
                continue;

            if (!tags.Add(s[i]))
                return false;
        }

        count = tags.Count;
        return true;
    }
}