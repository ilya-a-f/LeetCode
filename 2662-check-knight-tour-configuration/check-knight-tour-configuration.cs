public class Solution
{
    public bool CheckValidGrid(int[][] grid)
    {
        var n = grid.Length;

        if (grid[0][0] != 0)
            return false;

        // Pre-build reverse index: move number → (row, col), built in one O(n²) pass
        var pos = new (int Row, int Col)[n * n];
        for (var r = 0; r < n; r++)
            for (var c = 0; c < n; c++)
                pos[grid[r][c]] = (r, c);          // invert the grid mapping

        for (var i = 1; i < n * n; i++)
        {
            // Direct delta check replaces scanning 8 neighbors per step
            var (dr, dc) = (Math.Abs(pos[i].Row - pos[i - 1].Row),
                            Math.Abs(pos[i].Col - pos[i - 1].Col));

            if (!((dr == 2 && dc == 1) || (dr == 1 && dc == 2)))
                return false;
        }

        return true;
    }
}