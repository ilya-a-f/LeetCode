public class Solution
{
    public int MatrixScore(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        for (var row = 0; row < m; row++)
            if (grid[row][0] == 0)
                FlipRow(row);

        for (var col = 0; col < n; col++)
            if (grid.Sum(row => row[col]) < m / 2.0)
                FlipCol(col);

        return grid.Sum(row => row.Aggregate(0, (a, i) => a << 1 | i));

        void FlipRow(int row)
        {
            for (var i = 0; i < n; i++)
                grid[row][i] ^= 1;
        }

        void FlipCol(int col)
        {
            for (var i = 0; i < m; i++)
                grid[i][col] ^= 1;
        }
    }
}