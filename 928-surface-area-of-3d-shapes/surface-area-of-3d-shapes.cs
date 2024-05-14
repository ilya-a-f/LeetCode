public class Solution
{
    public int SurfaceArea(int[][] grid)
    {
        var result = 0;

        for (var i = 0; i < grid.Length; i++)
        for (var j = 0; j < grid.Length; j++)
        {
            result += 2 * Math.Sign(grid[i][j]);
            result += SurfaceArea(i, j, -1,  0);
            result += SurfaceArea(i, j, +1,  0);
            result += SurfaceArea(i, j,  0, -1);
            result += SurfaceArea(i, j,  0, +1);
        }

        return result;

        int SurfaceArea(int i, int j, int x, int y)
        {
            var area = grid[i][j];

            if (i + x >= 0 && i + x < grid.Length &&
                j + y >= 0 && j + y < grid.Length)
                area -= grid[i + x][j + y];

            return Math.Max(0, area);
        }
    }
}