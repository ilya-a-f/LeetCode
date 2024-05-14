public class Solution
{
    public int SurfaceArea(int[][] grid)
    {
        var result = 0;

        for (var i = 0; i < grid.Length; i++)
        for (var j = 0; j < grid.Length; j++)
        {
            result += Math.Sign(grid[i][j]) * 2;
            result += GetValue(i, j, -1,  0);
            result += GetValue(i, j, +1,  0);
            result += GetValue(i, j,  0, -1);
            result += GetValue(i, j,  0, +1);
        }

        return result;

        int GetValue(int i, int j, int x, int y)
        {
            var adj = 0;
            if (i + x >= 0 && i + x < grid.Length &&
                j + y >= 0 && j + y < grid.Length)
                adj = grid[i + x][j + y];

            return Math.Max(0, grid[i][j] - adj);
        }
    }
}