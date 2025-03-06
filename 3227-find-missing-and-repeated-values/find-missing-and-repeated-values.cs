public class Solution
{
    public int[] FindMissingAndRepeatedValues(int[][] grid)
    {
        var n = grid.Length;

        for (var i = 0; i < n * n;)
        {
            var (rowS, colS) = int.DivRem(i, n);
            var currentValue = grid[rowS][colS];
            var (rowT, colT) = int.DivRem(currentValue - 1, n);

            if (grid[rowT][colT] != grid[rowS][colS])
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

        for (var val = 1; val <= n * n; val++)
        {
            var (row, col) = int.DivRem(val - 1, n);
            if (grid[row][col] != val)
                return [grid[row][col], val];
        }

        throw new Exception("Invalid input");
    }
}