public class Solution
{
    public int SurfaceArea(int[][] grid)
    {
        var result = 0;

        for (var i = 0; i < grid.Length; i++)
        for (var j = 0; j < grid.Length; j++)
        {
            result += Math.Sign(grid[i][j]) * 2;
            result += Math.Max(0, grid[i][j] - GetValue(i-1, j));
            result += Math.Max(0, grid[i][j] - GetValue(i+1, j));
            result += Math.Max(0, grid[i][j] - GetValue(i, j-1));
            result += Math.Max(0, grid[i][j] - GetValue(i, j+1));
        }

        return result;

        int GetValue(int row, int col)
        {
            if (row < 0 || row >= grid.Length ||
                col < 0 || col >= grid.Length)
                return 0;
            else
                return grid[row][col];
        }
    }
}