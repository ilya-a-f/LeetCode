public class Solution
{
    public int MaxMoves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        var move = 0;
        var curr = new bool[m];
        var prev = new bool[m];
        Array.Fill(prev, true);

        while (prev.Contains(true) && move++ < n)
        {
            for (int row = 0, col = move; row < m; row++)
            {
                curr[row]  = Prev(row    ) && Value(row, col) > Value(row    , col - 1);
                curr[row] |= Prev(row - 1) && Value(row, col) > Value(row - 1, col - 1);
                curr[row] |= Prev(row + 1) && Value(row, col) > Value(row + 1, col - 1);
            }

            (prev, curr) = (curr, prev);
        }

        return move - 1;

        bool Prev(int row) => row >= 0 && row < m && prev[row];

        int Value(int row, int col) =>
            row >= 0 && row < m && col >= 0 && col < n ? grid[row][col] : int.MinValue;
    }
}