public class Solution
{
    public int CountSquares(int[][] matrix)
    {
        var result = 0;
        var buf = new int[3];
        var m = matrix.Length;
        var n = matrix[0].Length;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            if (i > 0 && j > 0)
            {
                buf[0] = matrix[i - 1][j    ];
                buf[1] = matrix[i    ][j - 1];
                buf[2] = matrix[i - 1][j - 1];
                matrix[i][j] *= buf.Min() + 1;
            }

            result += matrix[i][j];
        }

        return result;
    }
}