public class Solution
{
    public int NumberOfPairs(int[][] points)
    {
        var result = 0;
        for (var i = 0; i < points.Length; i++)
        for (var j = 0; j < points.Length; j++)
        {
            if (i == j)
                continue;

            if (points[i][0] > points[j][0] ||
                points[i][1] < points[j][1])
                continue;

            var found = false;
            for (var k = 0; k < points.Length; k++)
            {
                if (k == i || k == j)
                    continue;

                if (points[i][0] <= points[k][0] && points[k][0] <= points[j][0] &&
                    points[j][1] <= points[k][1] && points[k][1] <= points[i][1])
                    found = true;
            }

            if (!found)
                result += 1;
        }

        return result;
    }
}