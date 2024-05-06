public class Solution
{
    public int IslandPerimeter(int[][] grid)
    {
        var rows = grid.Length;
        var cols = grid.First().Length;
        var land = 0;
        var conn = 0;

        for (var i = 0; i < rows; i++)
        for (var j = 0; j < cols; j++)
        {
            land += grid[i][j];
            conn += i == 0 ? 0 : grid[i][j] * grid[i - 1][j];
            conn += j == 0 ? 0 : grid[i][j] * grid[i][j - 1];
        }

        return land * 4 - 2 * conn;
    }
}