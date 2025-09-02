public class Solution
{
    public int NumberOfPairs(int[][] points)
    {
        var result = 0;
        for (var a = 0; a < points.Length; a++)
        for (var b = 0; b < points.Length; b++)
        {
            var valid = a != b &&
                points[a][0] <= points[b][0] &&
                points[a][1] >= points[b][1];

            for (var i = 0; i < points.Length && valid; i++)
            {
                valid = !(i != a && i != b &&
                    points[a][0] <= points[i][0] &&
                    points[i][0] <= points[b][0] &&
                    points[b][1] <= points[i][1] &&
                    points[i][1] <= points[a][1]);
            }

            result += valid ? 1 : 0;
        }

        return result;
    }
}