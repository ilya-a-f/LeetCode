public class Solution
{
    public int MaxPointsInsideSquare(int[][] points, string s)
    {
        var left = 0;
        var right = int.MaxValue;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (!IsSquareValid(mid, out var _))
                right = mid;
            else
                left = mid + 1;
        }

        return IsSquareValid(left - 1, out var result) ? result : 0;

        bool IsSquareValid(int len, out int count)
        {
            count = 0;
            var tags = new HashSet<char>();

            for (var i = 0; i < points.Length; i++)
            {
                var x = points[i][0];
                var y = points[i][1];

                if (Math.Abs(x) <= len && Math.Abs(y) <= len)
                {
                    if (tags.Add(s[i]))
                        count += 1;
                    else
                        return false;
                }
            }

            return true;
        }
    }
}