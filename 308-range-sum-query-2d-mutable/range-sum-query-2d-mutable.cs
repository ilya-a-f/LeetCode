public class NumMatrix
{
    private int[][] matrix;
    private int[,] blockSum;
    private int m, mSqrt, mBlock;
    private int n, nSqrt, nBlock;

    public NumMatrix(int[][] matrix)
    {
        this.matrix = matrix;
        this.m = matrix.Length;
        this.n = matrix[0].Length;
        this.mSqrt = (int)Math.Sqrt(m);
        this.nSqrt = (int)Math.Sqrt(n);
        this.mBlock = (m + mSqrt - 1) / mSqrt;
        this.nBlock = (n + nSqrt - 1) / nSqrt;
        this.blockSum = new int[mBlock, nBlock];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var i = row / mSqrt;
            var j = col / nSqrt;
            blockSum[i, j] += matrix[row][col];
        }
    }

    public void Update(int row, int col, int val)
    {
        var i = row / mSqrt;
        var j = col / nSqrt;
        blockSum[i, j] += val - matrix[row][col];
        matrix[row][col] = val;
    }

    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var result = 0;
        var i1 = row1 / mSqrt;
        var j1 = col1 / nSqrt;
        var i2 = row2 / mSqrt;
        var j2 = col2 / nSqrt;

        for (var i = i1; i <= i2; i++)
        for (var j = j1; j <= j2; j++)
        {
            var rowStart = i * mSqrt;
            var colStart = j * nSqrt;

            var rowEnd = Math.Min(m - 1, rowStart + mSqrt - 1);
            var colEnd = Math.Min(n - 1, colStart + nSqrt - 1);

            if (rowStart >= row1 && rowEnd <= row2 &&
                colStart >= col1 && colEnd <= col2)
            {
                result += blockSum[i, j];
                continue;
            }

            var top = int.Clamp(row1, rowStart, rowEnd);
            var left = int.Clamp(col1, colStart, colEnd);
            var right = int.Clamp(col2, colStart, colEnd);
            var bottom = int.Clamp(row2, rowStart, rowEnd);

            for (var r = top; r <= bottom; r++)
            for (var c = left; c <= right; c++)
                result += matrix[r][c];
        }

        return result;
    }
}