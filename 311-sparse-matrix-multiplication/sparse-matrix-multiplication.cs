public class Solution
{
    public int[][] Multiply(int[][] mat1, int[][] mat2)
    {
        var m = mat1.Length;
        var k = mat1[0].Length;
        var n = mat2[0].Length;
        var result = Array.ConvertAll(new int[m], _ => new int[n]);

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        for (var i = 0; i < k; i++)
        {
            result[r][c] += mat1[r][i] * mat2[i][c];
        }

        return result;
    }
}