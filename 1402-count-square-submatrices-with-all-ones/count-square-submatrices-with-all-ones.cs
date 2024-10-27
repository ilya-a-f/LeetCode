public class Solution
{
    public int CountSquares(int[][] matrix)
    {
        var buf = new int[3];
        var m = matrix.Length;
        var n = matrix[0].Length;

        for (var i = 1; i < m; i++)
        for (var j = 1; j < n; j++)
        {
            buf[0] = matrix[i - 1][j    ];
            buf[1] = matrix[i    ][j - 1];
            buf[2] = matrix[i - 1][j - 1];
            matrix[i][j] *= buf.Min() + 1;
        }

        return matrix.Sum(row => row.Sum());
    }
}