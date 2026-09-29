public class Solution
{
    public bool HasValidPath(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var dp = new Int128[n + 1];
        dp[1] |= 1;

        for (var row = 0; row < m; row++)
        for (var col = 1; col <= n; col++)
        {
            var left = grid[row][col - 1] == '(';
            dp[col] = left ? dp[col] << 1 : dp[col] >> 1;
            dp[col] |= left ? dp[col - 1] << 1 : dp[col - 1] >> 1;
        }

        return (dp[^1] & 1) != 0;
    }
}