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

    List<(int Row, int Col)> FindBombs(char[][] grid)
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
        var explosions = new Queue<(int, int)>();

        foreach (var (r, c) in bombs)
        {
            if (CellAt(r - 1, c) == Box ||
                CellAt(r + 1, c) == Box ||
                CellAt(r, c - 1) == Box ||
                CellAt(r, c + 1) == Box)
                explosions.Enqueue((r, c));
        }

        while (explosions.Count > 0)
        {
            var (row, col) = explosions.Dequeue();

            for (var r = row - 1; r <= row + 1; r++)
            for (var c = col - 1; c <= col + 1; c++)
            {
                if (CellAt(r, c) == Box)
                    grid[r][c] = Empty;
            }
        }

        char CellAt(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            grid[row][col] : '\0';
    }

    bool DoGravity(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var somethingHappens = false;

        for (var r = m - 2; r >= 0; r--)
        for (var c = n - 1; c >= 0; c--)
        {
            if (grid[r][c] == Box &&
                grid[r + 1][c] == Empty)
            {
                somethingHappens = true;
                grid[r + 1][c] = Box;
                grid[r][c] = Empty;
            }
        }

        return somethingHappens;
    }
}