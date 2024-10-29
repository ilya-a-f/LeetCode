public class Solution
{
    public int MaxMoves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var curr = new bool[m];
        var prev = new bool[m];
        Array.Fill(prev, true);
        var col = 1;

        while (col < n && prev.Contains(true))
        {
            for (var row = 0; row < m; row++)
            {
                curr[row]  = Prev(row    ) && Value(row, col) > Value(row    , col - 1);
                curr[row] |= Prev(row - 1) && Value(row, col) > Value(row - 1, col - 1);
                curr[row] |= Prev(row + 1) && Value(row, col) > Value(row + 1, col - 1);
            }

            (prev, curr) = (curr, prev);
            if (!prev.Contains(true))
                return col - 1;
            col++;
        }

        return col - 1;

        bool Prev(int row) => row >= 0 && row < m && prev[row];

        int Value(int row, int col) =>
            row >= 0 && row < m && col >= 0 && col < n ? grid[row][col] : int.MinValue;
    }
}