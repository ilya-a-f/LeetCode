public class Solution
{
    const int Barren = 0;
    const int Fertile = 1;    

    public int CountPyramids(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        result += CountInversePyramids(grid);
        Reverse(grid);
        result += CountInversePyramids(grid);
        return result;

        int CountInversePyramids(int[][] grid)
        {
            var result = 0;
            var m = grid.Length;
            var n = grid[0].Length;

            var dpDir = new int[m, n];
            var dpInv = new int[m, n];

            for (var i = m - 1; i >= 0; i--)
            for (var j = n - 1; j >= 0; j--)
            {
                if (grid[i][j] == Barren)
                    continue;

                dpDir[i, j] = int.MaxValue;
                dpDir[i, j] = Math.Min(dpDir[i, j], Get(dpDir, i + 1, j - 1));
                dpDir[i, j] = Math.Min(dpDir[i, j], Get(dpDir, i + 1, j + 0));
                dpDir[i, j] = Math.Min(dpDir[i, j], Get(dpDir, i + 1, j + 1));
                dpDir[i, j] += 1;
                result += dpDir[i, j] - 1;
            }

            return result;
        }

        void Reverse(int[][] grid)
        {
            var top = 0;
            var bot = grid.Length - 1;

            for (; top < bot; top++, bot--)
                (grid[top], grid[bot]) = (grid[bot], grid[top]);
        }

        int Get(int[,] dp, int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            dp[row, col] : 0;
    }
}