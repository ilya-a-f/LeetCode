public class Solution
{
    public int NumberOfPairs(int[][] points)
    {
        var result = 0;
        for (var a = 0; a < points.Length; a++)
        for (var b = 0; b < points.Length; b++)
        {
            var invalid = a == b ||
                points[a][0] > points[b][0] ||
                points[a][1] < points[b][1];

            for (var i = 0; i < points.Length && !invalid; i++)
            {
                invalid = i != a && i != b &&
                    points[a][0] <= points[i][0] &&
                    points[i][0] <= points[b][0] &&
                    points[b][1] <= points[i][1] &&
                    points[i][1] <= points[a][1];
            }

            result += invalid ? 0 : 1;
        }

        return result;
    }
}