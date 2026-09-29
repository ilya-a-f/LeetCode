public class Solution
{
    public bool HasValidPath(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        UInt128 prevCol = UInt128.Zero;
        Span<UInt128> dp = stackalloc UInt128[n];

        dp[0] = UInt128.One;

        for (var row = 0; row < m; row++, prevCol = 0)
        for (var col = 0; col < n; col++)
        {
            var open = grid[row][col] == '(';
            dp[col]  = open ? dp[col] << 1 : dp[col] >> 1;
            dp[col] |= open ? prevCol << 1 : prevCol >> 1;
            prevCol  = dp[col];
        }

        return UInt128.IsOddInteger(dp[^1]);
    }
}