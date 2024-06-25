public class NumMatrix
{
    int[][] psums = new int[0][];

    public NumMatrix(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;

        psums = Enumerable.Range(0, m + 1)
            .Select(_ => new int[n + 1])
            .ToArray();

        for (var i = 1; i <= m; i++)
        for (var j = 1; j <= n; j++)
        {
            psums[i][j] = matrix[i - 1][j - 1];
            psums[i][j] += psums[i    ][j - 1];
            psums[i][j] += psums[i - 1][j    ];
            psums[i][j] -= psums[i - 1][j - 1];
        }
    }

    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var result = 0;
        result += psums[row2 + 1][col2 + 1];
        result -= psums[row1    ][col2 + 1];
        result -= psums[row2 + 1][col1    ];
        result += psums[row1    ][col1    ];
        return result;
    }
}