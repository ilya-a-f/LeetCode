public class Solution
{
    public int MaxPointsInsideSquare(int[][] points, string s)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var (isValid, _) = IsValidSquare(points, s, mid);

            if (isValid)
                left = mid + 1;
            else
                right = mid;
        }

        var (_, result) = IsValidSquare(points, s, left - 1);
        return result;
    }

    public (bool isValid, int count) IsValidSquare(int[][] points, string s, int len)
    {
        var tags = 0;

        for (var i = 0; i < points.Length; i++)
        {
            var x = points[i][0];
            var y = points[i][1];
            var tag = s[i];

            if (Math.Abs(x) > len || Math.Abs(y) > len)
                continue;

            if ((tags & 1 << tag) != 0)
                return (false, 0);

            tags |= 1 << tag;
        }

        return (true, int.PopCount(tags));
    }
}