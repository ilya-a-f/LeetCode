public class Solution
{
    static readonly (int, int)[] Moves =
    [
        (+2, +1), (+1, +2), (-1, +2), (-2, +1),
        (-2, -1), (-1, -2), (+1, -2), (+2, -1),
    ];

    public bool CheckValidGrid(int[][] grid)
    {
        var n = grid.Length;
        var (row, col) = (0, 0);

        if (grid[row][col] != 0)
            return false;

        for (var i = 1; i < n * n; i++)
        {
            var found = false;

            foreach (var (dr, dc) in Moves)
            {
                if (row + dr is int nr &&
                    col + dc is int nc &&
                    nr >= 0 && nr < n &&
                    nc >= 0 && nc < n &&
                    grid[nr][nc] == i)
                {
                    (row, col) = (nr, nc);
                    found = true;
                    break;
                }
            }

            if (!found)
                return false;
        }

        return true;
    }
}