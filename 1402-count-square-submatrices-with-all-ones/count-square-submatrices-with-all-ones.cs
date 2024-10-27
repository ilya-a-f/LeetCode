public class Solution
{
    public int CountSquares(int[][] matrix)
    {
        for (var i = 1; i < matrix.Length; i++)
        for (var j = 1; j < matrix[0].Length; j++)
        {
            var top  = matrix[i - 1][j    ];
            var left = matrix[i    ][j - 1];
            var diag = matrix[i - 1][j - 1];
            var min  = new[] { matrix[i - 1][j    ], matrix[i    ][j - 1], matrix[i - 1][j - 1] }.Min();
            matrix[i][j] *= min + 1;
        }

        return matrix.Sum(row => row.Sum());
    }
}