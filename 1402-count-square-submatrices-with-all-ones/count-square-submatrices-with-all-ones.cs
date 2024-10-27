public class Solution
{
    public int CountSquares(int[][] matrix)
    {
        for (var i = 0; i < matrix.Length; i++)
        for (var j = 0; j < matrix[0].Length; j++)
        {
            var top  = (i - 1 >= 0) ? matrix[i - 1][j] : 0;
            var left = (j - 1 >= 0) ? matrix[i][j - 1] : 0;
            var diag = (i - 1 >= 0 && j - 1 >= 0) ? matrix[i - 1][j - 1] : 0;
            var min  = Math.Min(top, Math.Min(diag, left));
            matrix[i][j] *= min + 1;
        }

        return matrix.Sum(row => row.Sum());
    }
}