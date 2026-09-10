public class Solution
{
    public int CountSubmatrices(int[][] grid, int k)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            grid[i][j] += Get(i - 1, j);
            grid[i][j] += Get(i, j - 1);
            grid[i][j] -= Get(i - 1, j - 1);
            result += grid[i][j] <= k ? 1 : 0;
        }

        return result;

        int Get(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            grid[row][col] : 0;
    }
}