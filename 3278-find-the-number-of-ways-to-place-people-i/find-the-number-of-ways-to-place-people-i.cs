public class Solution
{
    public int NumberOfPairs(int[][] points)
    {
        var result = 0;
        for (var a = 0; a < points.Length; a++)
        for (var b = 0; b < points.Length; b++)
        {
            if (a == b)
                continue;

            if (points[a][0] > points[b][0] ||
                points[a][1] < points[b][1])
                continue;

            var inside = false;
            for (var i = 0; i < points.Length && !inside; i++)
            {
                if (i == a || i == b)
                    continue;

                if (points[a][0] <= points[i][0] && points[i][0] <= points[b][0] &&
                    points[b][1] <= points[i][1] && points[i][1] <= points[a][1])
                    inside = true;
            }

            result += inside ? 0 : 1;
        }

        return result;
    }
}