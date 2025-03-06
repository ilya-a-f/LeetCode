public class Solution
{
    public int[] FindMissingAndRepeatedValues(int[][] grid)
    {
        var n = grid.Length;

        // sorting
        for (var i = 1; i <= n * n;)
        {
            var (rowS, colS) = int.DivRem(i - 1, n);
            var (rowT, colT) = int.DivRem(grid[rowS][colS] - 1, n);

            if (grid[rowS][colS] != grid[rowT][colT])
            {
                // swap source and target
                var src = grid[rowS][colS];
                var tgt = grid[rowT][colT];
                grid[rowS][colS] = tgt;
                grid[rowT][colT] = src;
            }
            else
                i += 1;
        }

        // find result
        for (var i = 1; i <= n * n; i++)
        {
            var (row, col) = int.DivRem(i - 1, n);
            if (grid[row][col] != i)
                return [grid[row][col], i];
        }

        // invalid input
        return [];
    }
}