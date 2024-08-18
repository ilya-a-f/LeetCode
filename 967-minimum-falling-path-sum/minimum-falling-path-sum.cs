public class Solution
{
    public int MinFallingPathSum(int[][] matrix)
    {
        var n = matrix.Length;

        for (var i = 1; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            var min = matrix[i - 1][j];

            if (j - 1 >= 0)
                min = Math.Min(matrix[i - 1][j - 1], min);

            if (j + 1 < n)
                min = Math.Min(matrix[i - 1][j + 1], min);

            matrix[i][j] += min;
        }

        return matrix[^1].Min();
    }
}