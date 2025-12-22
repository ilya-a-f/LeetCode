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
            var isValid = r >= 0 && r < m && c >= 0 && c < n;
            if (isValid && visited[r, c])
                return false;

            var foundBorder = !isValid || grid[r][c] != original;
            if (foundBorder || visited[r, c])
                return foundBorder;

            visited[r, c] = true;

            if (Fill(r + 1, c) | Fill(r, c + 1) |
                Fill(r - 1, c) | Fill(r, c - 1))
                grid[r][c] = color;

            return foundBorder;
        }
    }
}