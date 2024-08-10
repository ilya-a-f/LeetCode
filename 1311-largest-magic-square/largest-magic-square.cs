public class Solution
{
    public int LargestMagicSquare(int[][] grid)
    {
        var max = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        for (var i = 0; i < m - max; i++)
        for (var j = 0; j < n - max; j++)
        for (var k = Math.Min(m - i, n - j); k > max; k--)
        {
            if (IsMagicSquare(i, j, k))
                max = k;
        }

        return max;

        bool IsMagicSquare(int i, int j, int k)
        {
            var diag1 = 0;
            var diag2 = 0;

            // check sums of diagonals
            for (var x = 0; x < k; x++)
            {
                var y = k - x - 1;
                diag1 += grid[i + x][j + x];
                diag2 += grid[i + y][j + x];
            }

            if (diag1 != diag2)
                return false;

            // check sums of rows and columns
            Span<int> rows = stackalloc int[k];
            Span<int> cols = stackalloc int[k];

            for (var row = 0; row < k; row++)
            {
                for (var col = 0; col < k; col++)
                {
                    rows[row] += grid[i + row][j + col];
                    cols[col] += grid[i + row][j + col];
                }

                if (rows[row] != diag1)
                    return false;
            }

            return cols.IndexOfAnyExcept(diag1) == -1;
        }
    }
}