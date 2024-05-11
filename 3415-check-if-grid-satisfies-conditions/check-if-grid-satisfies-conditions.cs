public class Solution
{
    public bool SatisfiesConditions(int[][] grid)
    {
        var result = true;
        var m = grid.Length;
        var n = grid[0].Length;

        for (var i = 0; i < m && result; i++)
        for (var j = 0; j < n && result; j++)
        {
            result &= i == m - 1 || grid[i][j] == grid[i + 1][j];
            result &= j == n - 1 || grid[i][j] != grid[i][j + 1];
        }

        return result;        
    }
}