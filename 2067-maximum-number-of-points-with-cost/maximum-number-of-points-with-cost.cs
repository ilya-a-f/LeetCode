public class Solution
{
    public long MaxPoints(int[][] points)
    {
        var m = points.Length;
        var n = points[0].Length;
        var (lmax, rmax) = (0L, 0L);
        var curr = new long[n];

        for (var i = 0; i < m; i++)
        {
            (lmax, rmax) = (0L, 0L);
            (var prev, curr) = (curr, new long[n]);

            for (var j = 0; j < n; j++)
            {
                var k = n - j - 1;
                lmax = Math.Max(prev[j], --lmax);
                rmax = Math.Max(prev[k], --rmax);
                curr[j] = Math.Max(curr[j], points[i][j] + lmax);
                curr[k] = Math.Max(curr[k], points[i][k] + rmax);
            }
        }

        return curr.Max();
    }
}