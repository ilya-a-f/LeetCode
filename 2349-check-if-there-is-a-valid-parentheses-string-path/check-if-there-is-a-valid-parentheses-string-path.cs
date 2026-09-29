public class Solution
{
    public bool HasValidPath(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        if (int.IsOddInteger(m + n - 1) ||
            grid[0][0] == ')')
            return false;

        Span<UInt128> dp = stackalloc UInt128[n];
        dp[0] = UInt128.One;
        var rowValue = UInt128.Zero;

        for (var row = 0; row < m; row++, rowValue = 0)
        for (var col = 0; col < n; col++)
        {
            if (col > 0)
                dp[col] |= dp[col - 1];

            if (grid[row][col] == '(')
                dp[col] <<= 1;
            else
                dp[col] >>= 1;
            
            rowValue |= dp[col];
            if (col + 1 == n && rowValue == 0)
                return false;
        }

        return UInt128.IsOddInteger(dp[^1]);
    }
}