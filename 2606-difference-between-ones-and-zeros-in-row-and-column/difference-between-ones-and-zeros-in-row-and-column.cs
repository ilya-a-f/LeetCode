public class Solution
{
    public int[][] OnesMinusZeros(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var diff = new int[m][];
        var onesRow = new int[m];
        var onesCol = new int[n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            onesRow[i] += grid[i][j]; 
            onesCol[j] += grid[i][j];
        }

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            diff[i] ??= new int[n];
            diff[i][j] += 2 * onesRow[i];
            diff[i][j] += 2 * onesCol[j];
            diff[i][j] -= n + m;
        }

        return diff;
    }
}