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
        {
            var i = row / mSqrt;
            matrixSum[i] ??= new int[nSum];
    
            for (var col = 0; col < n; col++)
            {            
                var j = col / nSqrt;
                matrixSum[i][j] += matrix[row][col];
            }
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
            var i = row / mSqrt;
            var blockRow = i * mSqrt;

            for (var col = col1; col <= col2; col++)
            {
                var j = col / nSqrt;
                var blockCol = j * nSqrt;

                if (row % mSqrt == 0 && row + mSqrt < row2 &&
                    col % nSqrt == 0 && col + nSqrt < col2)
                {
                    sum += matrixSum[i][j];
                    col += nSqrt - 1;
                    continue;
                }

                if (col % nSqrt == 0 &&
                    blockRow >= row1 && blockRow + mSqrt < row2 &&
                    blockCol >= col1 && blockCol + nSqrt < col2)
                {
                    col += nSqrt - 1;
                    continue;
                }

                sum += matrix[row][col];
            }
        }

        return sum;
    }
}