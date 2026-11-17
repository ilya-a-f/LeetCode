public class Solution
{
    public int NumSubmat(int[][] matrix)
    {
        var result = 0;
        var m = matrix.Length;
        var n = matrix[0].Length;

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            var width = int.MaxValue;

            if (matrix[r][c] == 1 && c > 0)
                matrix[r][c] += matrix[r][c - 1];

            for (var i = r; i >= 0; i--)
            {
                width = Math.Min(width, matrix[i][c]);
                result += width;
            }
        }

        return result;
    }
}