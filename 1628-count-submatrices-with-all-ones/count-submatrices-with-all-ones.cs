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
            if (matrix[r][c] == 1 && c > 0)
                matrix[r][c] += matrix[r][c - 1];

            var min = int.MaxValue;

            for (var i = r; i >= 0; i--)
            {
                min = Math.Min(matrix[i][c], min);
                result += min;
            }
        }

        return result;
    }
}