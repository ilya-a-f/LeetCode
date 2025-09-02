public class Solution
{
    const int x = 0;
    const int y = 1;

    public int NumberOfPairs(int[][] points)
    {
        var result = 0;
        for (var a = 0; a < points.Length; a++)
        for (var b = 0; b < points.Length; b++)
        {
            var valid = a != b &&
                points[a][x] <= points[b][x] &&
                points[a][y] >= points[b][y];

            for (var i = 0; valid && i < points.Length; i++)
            {
                valid = i == a || i == b ||
                    points[a][x] > points[i][x] ||
                    points[i][x] > points[b][x] ||
                    points[b][y] > points[i][y] ||
                    points[i][y] > points[a][y];
            }

            result += valid ? 1 : 0;
        }

        return result;
    }
}