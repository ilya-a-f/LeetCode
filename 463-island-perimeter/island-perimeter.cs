public class Solution
{
    public int IslandPerimeter(int[][] grid)
    {
        var result = 0;
        var rows = grid.Length;
        var cols = grid.First().Length;

        for (var i = 0; i < rows; i++)
        for (var j = 0; j < cols; j++)
        {
            result += grid[i][j] << 2;
            result -= i == 0 ? 0 : grid[i][j] * grid[i - 1][j] << 1;
            result -= j == 0 ? 0 : grid[i][j] * grid[i][j - 1] << 1;
        }

        return result;
    }
}