public class Solution
{
    public long MaxPoints(int[][] points)
    {
        var m = points.Length;
        var n = points[0].Length;
        var dp = Array.ConvertAll(points, _ => new long[n]);
        dp[0] = [..points[0]];

        for (var i = 1; i < m; i++)
        {
            long left = 0L, right = 0L;

            for (var j = 0; j < n; j++, left--)
            {
                left = Math.Max(dp[i - 1][j], left);
                dp[i][j] = Math.Max(dp[i][j], points[i][j] + left);
            }
        
            
            for (var k = n - 1; k >= 0; k--, right--)
            {
                right = Math.Max(dp[i - 1][k], right);
                dp[i][k] = Math.Max(dp[i][k], points[i][k] + right);
            }
        }

        return dp[^1].Max();
    }
}