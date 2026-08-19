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

        var i1 = (row1 + mSqrt - 1) / mSqrt;
        var i2 = (row2         + 1) / mSqrt;
        var j1 = (col1 + nSqrt - 1) / nSqrt;
        var j2 = (col2         + 1) / nSqrt;

        for (var i = i1; i < i2; i++)
        for (var j = j1; j < j2; j++)
            sum += matrixSum[i][j];

        // CHANGE: pass row1/col1/row2/col2 explicitly instead of relying on closure capture
        sum += SumRegionDirect(row1, col1, i1 * mSqrt - 1, col2, row1, col1, row2, col2);
        sum += SumRegionDirect(i1 * mSqrt, col1, i2 * mSqrt - 1, j1 * nSqrt - 1, row1, col1, row2, col2);
        sum += SumRegionDirect(i1 * mSqrt, j2 * nSqrt, i2 * mSqrt - 1, col2, row1, col1, row2, col2);
        sum += SumRegionDirect(Math.Max(i2 * mSqrt, i1 * mSqrt), col1, row2, col2, row1, col1, row2, col2);

        return sum;
    }

    // CHANGE: plain private instance method (no captured variables, no closure indirection) —
    // bounds to clamp against (row1, col1, row2, col2) are now explicit parameters.
    private int SumRegionDirect(int top, int left, int bottom, int right, int row1, int col1, int row2, int col2)
    {
        var sum = 0;

        top = Math.Max(top, row1);
        left = Math.Max(left, col1);
        right = Math.Min(right, col2);
        bottom = Math.Min(bottom, row2);

        for (var row = top; row <= bottom; row++)
        for (var col = left; col <= right; col++)
            sum += matrix[row][col];

        return sum;
    }
}