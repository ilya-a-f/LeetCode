public class Solution
{
    const char Box = '#';
    const char Bomb = '*';
    const char Empty = '-';
    const char Explosion = 'E';

    public char[][] FinalGrid(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var bombs = FindBombs();

        do { DoExplosions(); }
        while (DoGravity());

        return grid;

        char CellAt(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            grid[row][col] : '\0';

        List<(int Row, int Col)> FindBombs()
        {
            var bombs = new List<(int, int)>();

            for (var r = 0; r < m; r++)
            for (var c = 0; c < n; c++)
            {
                if (grid[r][c] == Bomb)
                    bombs.Add((r, c));
            }

            return bombs;
        }

        void DoExplosions()
        {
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
        }

        bool DoGravity()
        {
            var somethingHappens = false;

            for (var r = m - 2; r >= 0; r--)
            for (var c = n - 1; c >= 0; c--)
            {
                if (grid[r][c] == Box &&
                    grid[r + 1][c] == Empty)
                {
                    grid[r][c] = Empty;
                    grid[r + 1][c] = Box;
                    somethingHappens = true;
                }
            }

            return somethingHappens;
        }
    }
}