public class Solution
{
    public int[][] ColorBorder(int[][] grid, int row, int col, int color)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var visited = new bool[m, n];
        var original = grid[row][col];
        Fill(row, col);
        return grid;

        bool Fill(int r, int c)
        {
            // Out of bounds - border
            if (r < 0 || r >= m || c < 0 || c >= n)
                return true;

            // Already in component, not a border
            if (visited[r, c])
                return false;

            // Different color - border
            if (grid[r][c] != original)
                return true;

            visited[r, c] = true;

            if (Fill(r + 1, c) | Fill(r, c + 1) |
                Fill(r - 1, c) | Fill(r, c - 1))
                grid[r][c] = color;

            return false;
}
    }
}