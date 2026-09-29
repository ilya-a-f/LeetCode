public class Solution
{
    public bool HasValidPath(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var dp = new Int128[n];
        dp[0] |= 1;

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var increase = grid[row][col] == '(';

            dp[col] = increase
                ? dp[col] << 1
                : dp[col] >> 1;

            if (col > 0)
                dp[col] |= increase
                    ? dp[col - 1] << 1
                    : dp[col - 1] >> 1;
        }

        return (dp[^1] & 1) != 0;
    }
}