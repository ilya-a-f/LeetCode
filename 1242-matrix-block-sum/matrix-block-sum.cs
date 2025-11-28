public class Solution
{
    public int[][] MatrixBlockSum(int[][] mat, int k)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var result = new int[m][];
        var prefix = new int[m + 1, n + 1];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            prefix[i + 1, j + 1] += mat[i][j];
            prefix[i + 1, j + 1] -= prefix[i, j];
            prefix[i + 1, j + 1] += prefix[i, j + 1];
            prefix[i + 1, j + 1] += prefix[i + 1, j];
        }

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            result[i] ??= new int[n];
            var row1 = int.Max(i - k, 0);
            var col1 = int.Max(j - k, 0);
            var row2 = int.Min(i + k + 1, m);
            var col2 = int.Min(j + k + 1, n);
            result[i][j] += prefix[row2, col2];
            result[i][j] -= prefix[row1, col2];
            result[i][j] -= prefix[row2, col1];
            result[i][j] += prefix[row1, col1];
        }

        return result;
    }
}