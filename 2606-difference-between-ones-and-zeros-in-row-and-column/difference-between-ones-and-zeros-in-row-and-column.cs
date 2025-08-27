public class Solution
{
    public int[][] OnesMinusZeros(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var onesRow = new int[m];
        var onesCol = new int[n];
        var zerosRow = new int[m];
        var zerosCol = new int[n];

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            if (grid[r][c] == 1)
            {
                onesRow[r] += 1; 
                onesCol[c] += 1;
            }
            else
            {
                zerosRow[r] += 1;
                zerosCol[c] += 1;
            }
        }

        var diff = new int[m][];
        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            diff[i] ??= new int[n];
            diff[i][j] += onesRow[i] + onesCol[j];
            diff[i][j] -= zerosRow[i] + zerosCol[j];
        }

        return diff;
    }
}