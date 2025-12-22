public class Solution
{
    static (int, int)[] steps = [(-1, 0), (+1, 0), (0, -1), (0, +1)];

    public int[][] ColorBorder(int[][] grid, int row, int col, int color)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = Array.ConvertAll(grid, row => row.ToArray());
        var original = grid[row][col];
        var visited = new bool[m, n];
        Fill(row, col);
        return result;

        void Fill(int r, int c)
        {
            if (visited[r, c])
                return;

            var isBorder = false;
            visited[r, c] = true;

            foreach (var (dr, dc) in steps)
            {
                var nr = r + dr;
                var nc = c + dc;
                var isValid = nr >= 0 && nr < m && nc >= 0 && nc < n;
                isBorder |= !isValid || grid[nr][nc] != original;

                if (isValid && !visited[nr, nc] && grid[nr][nc] == original)
                    Fill(nr, nc);
            }

            if (isBorder)
                result[r][c] = color;
        }
    }
}