public class Solution
{
    public bool HasValidPath(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var dp = new Int128[m, n];

        if (grid[0][0] == ')')
            return false;
        
        dp[0, 0] |= 1 << 1;

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (row == 0 && col == 0)
                continue;

            var increase = grid[row][col] == '(';

            if (row > 0)
                dp[row, col] |= increase
                    ? dp[row - 1, col] << 1
                    : dp[row - 1, col] >> 1;

            if (col > 0)
                dp[row, col] |= increase
                    ? dp[row, col - 1] << 1
                    : dp[row, col - 1] >> 1;
        }

        return (dp[m - 1, n - 1] & 1) != 0;
    }
}