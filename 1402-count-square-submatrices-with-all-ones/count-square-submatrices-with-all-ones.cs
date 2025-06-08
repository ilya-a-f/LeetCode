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
                var a = matrix[i - 1][j    ];
                var b = matrix[i    ][j - 1];
                var c = matrix[i - 1][j - 1];

                if (matrix[i][j] == 1)
                    matrix[i][j] = Min(a, b, c) + 1;
            }

            result += matrix[i][j];
        }

        return result;

        static int Min(int a, int b, int c) =>
            Math.Min(a, Math.Min(b, c));
    }
}