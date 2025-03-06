public class Solution
{
    public int[] FindMissingAndRepeatedValues(int[][] grid)
    {
        var n = grid.Length;

        for (var i = 0; i < n * n;)
        {
            var (srcRow, srcCol) = int.DivRem(i, n);
            var (dstRow, dstCol) = int.DivRem(grid[srcRow][srcCol] - 1, n);

            if (grid[dstRow][dstCol] != grid[srcRow][srcCol])
            {
                var value = grid[srcRow][srcCol];
                grid[srcRow][srcCol] = grid[dstRow][dstCol];
                grid[dstRow][dstCol] = value;
            }
            else
                i += 1;
        }

        for (var i = 1; i <= n * n; i++)
        {
            var (row, col) = int.DivRem(i - 1, n);
            if (grid[row][col] != i)
                return [grid[row][col], i];
        }

        throw new Exception("Unreachable code");
    }
}