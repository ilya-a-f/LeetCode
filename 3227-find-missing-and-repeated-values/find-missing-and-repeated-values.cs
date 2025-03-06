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
                // swap
                var source = grid[rowS][colS];
                var target = grid[rowT][colT];
                grid[rowS][colS] = target;
                grid[rowT][colT] = source;
            }
            else
                i += 1;
        }

        // finding
        for (var i = 1; i <= n * n; i++)
        {
            var (row, col) = int.DivRem(i - 1, n);
            if (grid[row][col] != i)
                return [grid[row][col], i];
        }

        return [];
    }
}