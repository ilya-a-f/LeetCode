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

            for (var c = 0; valid && c < points.Length; c++)
            {
                valid = c == a || c == b ||
                    points[a][x] > points[c][x] ||
                    points[c][x] > points[b][x] ||
                    points[b][y] > points[c][y] ||
                    points[c][y] > points[a][y];
            }

            result += valid ? 1 : 0;
        }

        return result;
    }
}