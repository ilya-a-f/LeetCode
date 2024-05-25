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
        var tags = new HashSet<char>();

        for (var i = 0; i < points.Length; i++)
        {
            if (Math.Abs(points[i][0]) > len ||
                Math.Abs(points[i][1]) > len)
                continue;

            if (!tags.Add(s[i]))
                return (false, 0);
        }

        return (true, tags.Count);
    }
}