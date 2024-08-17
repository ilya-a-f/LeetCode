public class Solution
{
    public long MaxPoints(int[][] points)
    {
        var m = points.Length;
        var n = points[0].Length;
        var dp = Array.ConvertAll(points, _ => new long[n]);
        dp[0] = [..points[0]];

        var lmax = 0L;
        var rmax = 0L;

        for (var i = 1; i < m; i++, lmax =  0, rmax =  0)
        for (var j = 0; j < n; j++, lmax -= 1, rmax -= 1)
        {
            var k = n - j - 1;
            lmax = Math.Max(dp[i - 1][j], lmax);
            rmax = Math.Max(dp[i - 1][k], rmax);
            dp[i][j] = Math.Max(dp[i][j], points[i][j] + lmax);
            dp[i][k] = Math.Max(dp[i][k], points[i][k] + rmax);
        }

        return dp[^1].Max();
    }
}