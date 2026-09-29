public class Solution
{
    public bool HasValidPath(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        if (grid[0][0] == ')' || int.IsOddInteger(m + n - 1))
            return false;

        var dp = new UInt128[n];
        var prevCol = UInt128.Zero;

        dp[0] |= 1;

        for (var row = 0; row < m; row++, prevCol = 0)
        for (var col = 0; col < n; col++)
        {
            var open = grid[row][col] == '(';
            dp[col]  = open ? dp[col] << 1 : dp[col] >> 1;
            dp[col] |= open ? prevCol << 1 : prevCol >> 1;
            prevCol  = dp[col];
        }

        return (dp[^1] & 1) != 0;
    }
}