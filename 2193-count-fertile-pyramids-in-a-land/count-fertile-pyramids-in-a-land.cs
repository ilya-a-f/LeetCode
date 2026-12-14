public class Solution
{
    const int Barren = 0;
    const int Fertile = 1;

    public int CountPyramids(int[][] grid)
    {
        var inverseCount = CountInversePyramids(grid);
        var uprightCount = CountInversePyramids(ReverseRows(grid));
        return inverseCount + uprightCount;
    }

    public int CountInversePyramids(int[][] grid)
    {
        var counter = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var dp = new int[m, n];

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            if (grid[r][c] == Fertile)
            {
                dp[r, c] = int.MaxValue;
                dp[r, c] = Math.Min(dp[r, c], GetAt(r - 1, c - 1));
                dp[r, c] = Math.Min(dp[r, c], GetAt(r - 1, c + 0));
                dp[r, c] = Math.Min(dp[r, c], GetAt(r - 1, c + 1));
                dp[r, c] = dp[r, c] + 1;
                counter += dp[r, c] - 1;
            }
        }

        return counter;

        int GetAt(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            dp[row, col] : 0;
    }

    public int[][] ReverseRows(int[][] grid)
    {
        var i = 0;
        var j = grid.Length - 1;
        var rows = new int[grid.Length][];

        for (; i <= j; i++, j--)
        {
            rows[i] = grid[j];
            rows[j] = grid[i];
        }

        return rows;
    }
}