public class Solution
{
    public int CountSquares(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;

        var result = 0;
        var sums = Array.ConvertAll(matrix, row => new int[n]);

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            var top  = i - 1 >= 0 ? sums[i - 1][j] : 0;
            var left = j - 1 >= 0 ? sums[i][j - 1] : 0;
            var diag = i - 1 >= 0 && j - 1 >= 0 ? sums[i - 1][j - 1] : 0;
            sums[i][j] = matrix[i][j] * (Math.Min(top, Math.Min(diag, left)) + 1);
            result += sums[i][j];
        }

        //foreach (var row in sums)
            //Console.WriteLine(string.Join(", ", row));

        return result;        
    }
}