public class NumMatrix
{
    private int[][] matrix;
    private int[][] matrixSum;
    private int m, mSqrt, mSum;
    private int n, nSqrt, nSum;

    public NumMatrix(int[][] matrix)
    {
        this.matrix = matrix;
        this.m = matrix.Length;
        this.n = matrix[0].Length;
        this.mSqrt = (int)Math.Sqrt(m);
        this.nSqrt = (int)Math.Sqrt(n);
        this.mSum = (m + mSqrt - 1) / mSqrt;
        this.nSum = (n + nSqrt - 1) / nSqrt;
        this.matrixSum = new int[mSum][];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var i = row / mSqrt;
            var j = col / nSqrt;
            matrixSum[i] ??= new int[nSum];
            matrixSum[i][j] += matrix[row][col];
        }
    }

    public void Update(int row, int col, int val)
    {
        var i = row / mSqrt;
        var j = col / nSqrt;
        matrixSum[i][j] -= matrix[row][col];
        matrixSum[i][j] += val;
        matrix[row][col] = val;
    }

    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var sum = 0;

        for (var row = row1; row <= row2; row++)
        {
            var (i, iRem) = int.DivRem(row, mSqrt);
            var blockRowStart = i * mSqrt;
            var blockRowEnd = Math.Min(m - 1, blockRowStart + mSqrt - 1);

            if (blockRowStart < row1 || blockRowEnd > row2)
            {
                for (var col = col1; col <= col2; col++)
                    sum += matrix[row][col];
                
                continue;
            }

            for (var col = col1; col <= col2; col++)
            {
                var (j, jRem) = int.DivRem(col, nSqrt);
                var blockColStart = j * nSqrt;
                var blockColEnd = Math.Min(n - 1, blockColStart + nSqrt - 1);
                
                if (blockColStart < col1 || blockColEnd > col2)
                {
                    var colEnd = Math.Min(col2, blockColEnd);
                    for (var r = blockRowStart; r <= blockRowEnd; r++)
                    for (var c = col; c <= colEnd; c++)
                        sum += matrix[r][c];

                    col = colEnd;
                    continue;
                }

                sum += matrixSum[i][j];
                col = blockColEnd;
            }

            row = blockRowEnd;
        }

        return sum;
    }
}