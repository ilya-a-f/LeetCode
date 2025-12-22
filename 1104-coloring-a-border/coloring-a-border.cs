public class Solution
{
    public int[][] ColorBorder(int[][] grid, int row, int col, int color)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var visited = new bool[m, n];
        var original = grid[row][col];

        var result = Array.ConvertAll(grid,
            row => row.ToArray());

        Fill(row, col);
        return result;

        bool Fill(int r, int c)
        {
            var isValid = r >= 0 && r < m && c >= 0 && c < n;
            var foundBorder = !isValid || grid[r][c] != original;
            if (foundBorder || visited[r, c])
                return foundBorder;

            visited[r, c] = true;

            if (Fill(r + 1, c) | Fill(r - 1, c) |
                Fill(r, c + 1) | Fill(r, c - 1))
                result[r][c] = color;

            return foundBorder;
        }
    }
}