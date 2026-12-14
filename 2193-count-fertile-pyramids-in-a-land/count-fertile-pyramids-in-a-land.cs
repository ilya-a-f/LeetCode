public class Solution
{
    const int Barren = 0;
    const int Fertile = 1;

    public int CountPyramids(int[][] grid)
    {
        var result1 = CountInversePyramids(grid);
        var result2 = CountInversePyramids(OverturnGrid(grid));
        return result1 + result2;

        int CountInversePyramids(int[][] grid)
        {
            var counter = 0;
            var m = grid.Length;
            var n = grid[0].Length;
            var dp = new int[m, n];

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                if (grid[i][j] == Barren)
                    continue;

                dp[i, j] = int.MaxValue;
                dp[i, j] = Math.Min(dp[i, j], Get(dp, i - 1, j - 1));
                dp[i, j] = Math.Min(dp[i, j], Get(dp, i - 1, j + 0));
                dp[i, j] = Math.Min(dp[i, j], Get(dp, i - 1, j + 1));
                dp[i, j] = dp[i, j] + 1;
                counter += dp[i, j] - 1;
            }

            return counter;

            int Get(int[,] dp, int row, int col) =>
                row >= 0 && row < m &&
                col >= 0 && col < n ?
                dp[row, col] : 0;
        }

        int[][] OverturnGrid(int[][] grid)
        {
            var top = 0;
            var bot = grid.Length - 1;
            var overturned = new int[grid.Length][];

            for (; top <= bot; top++, bot--)
            {
                overturned[top] = grid[bot];
                overturned[bot] = grid[top];
            }

            return overturned;
        }
    }
}