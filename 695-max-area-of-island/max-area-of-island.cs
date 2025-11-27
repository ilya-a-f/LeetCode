public class Solution
{
    public int MaxAreaOfIsland(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var visited = new bool[m, n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == 1 && !visited[i, j])
            {
                var area = GetArea(i, j);
                result = Math.Max(result, area);
            }
        }

        return result;

        int GetArea(int r, int c)
        {
            if (r < 0 || r >= m ||
                c < 0 || c >= n ||
                grid[r][c] == 0 ||
                visited[r, c])
                return 0;

            var area = 1;
            visited[r, c] = true;
            area += GetArea(r - 1, c);
            area += GetArea(r + 1, c);
            area += GetArea(r, c - 1);
            area += GetArea(r, c + 1);
            return area;
        }
    }
}