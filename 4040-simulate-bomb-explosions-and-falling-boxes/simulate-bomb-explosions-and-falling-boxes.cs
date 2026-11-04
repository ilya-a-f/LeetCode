public class Solution
{
    const char Box = '#';
    const char Bomb = '*';
    const char Empty = '-';

    public char[][] FinalGrid(char[][] grid)
    {
        var bombs = FindBombs(grid);

        do DoExplosions(grid, bombs);
        while (DoGravity(grid));

        return grid;
    }

    List<(int, int)> FindBombs(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var bombs = new List<(int, int)>();

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            if (grid[r][c] == Bomb)
                bombs.Add((r, c));
        }

        return bombs;
    }

    void DoExplosions(char[][] grid, List<(int, int)> bombs)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var triggeredBombs = new Queue<(int, int)>();

        foreach (var (r, c) in bombs)
        {
            if (CellAt(r - 1, c) == Box ||
                CellAt(r + 1, c) == Box ||
                CellAt(r, c - 1) == Box ||
                CellAt(r, c + 1) == Box)
                triggeredBombs.Enqueue((r, c));
        }

        while (triggeredBombs.Count > 0)
        {
            var (r, c) = triggeredBombs.Dequeue();

            for (var dr = -1; dr <= +1; dr++)
            for (var dc = -1; dc <= +1; dc++)
            {
                if (CellAt(r + dr, c + dc) == Box)
                    grid[r + dr][c + dc] = Empty;
            }
        }

        char CellAt(int r, int c) =>
            r >= 0 && r < m &&
            c >= 0 && c < n ?
            grid[r][c] : '\0';
    }

    bool DoGravity(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var anyBoxMoved = false;

        for (var r = m - 2; r >= 0; r--)
        for (var c = n - 1; c >= 0; c--)
        {
            if (grid[r][c] == Box &&
                grid[r + 1][c] == Empty)
            {
                grid[r + 1][c] = Box;
                grid[r][c] = Empty;
                anyBoxMoved = true;
            }
        }

        return anyBoxMoved;
    }
}