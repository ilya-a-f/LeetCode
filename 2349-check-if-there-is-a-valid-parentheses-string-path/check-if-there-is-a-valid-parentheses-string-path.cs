public class Solution
{
    public bool HasValidPath(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var dp = new Int128[n];
        var prev = Int128.Zero;
        dp[0] |= 1;

        for (var row = 0; row < m; row++, prev = Int128.Zero)
        for (var col = 0; col < n; col++)
        {
            var left = grid[row][col] == '(';
            dp[col] = left ? dp[col] << 1 : dp[col] >> 1;
            dp[col] |= left ? prev << 1 : prev >> 1;
            prev = dp[col];
        }

        return (dp[^1] & 1) != 0;
    }
}