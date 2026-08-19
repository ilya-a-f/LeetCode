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

        // CHANGE: compute block-boundary values once instead of re-deriving i1*mSqrt / i2*mSqrt /
        // j1*nSqrt / j2*nSqrt repeatedly across the four calls below.
        var i1Block = i1 * mSqrt;
        var i2Block = i2 * mSqrt;
        var j1Block = j1 * nSqrt;
        var j2Block = j2 * nSqrt;

        for (var i = i1; i < i2; i++)
        for (var j = j1; j < j2; j++)
            sum += matrixSum[i][j];

        // CHANGE: only clamp the single bound that can actually go out of range per term;
        // the other three are always within [row1,row2]/[col1,col2] by construction of i1/i2/j1/j2,
        // so no Math.Max/Math.Min is needed for them at all (down from 16 clamp calls to 4).
        sum += SumRegionDirect(row1, col1, Math.Min(row2, i1Block - 1), col2);
        sum += SumRegionDirect(i1Block, col1, i2Block - 1, Math.Min(col2, j1Block - 1));
        sum += SumRegionDirect(i1Block, Math.Max(col1, j2Block), i2Block - 1, col2);
        sum += SumRegionDirect(Math.Max(i2Block, i1Block), col1, row2, col2);

        return sum;
    }

    // CHANGE: no clamping logic inside anymore — just the raw sum. Smaller IL body makes this
    // far more likely to actually get inlined by the JIT (and AggressiveInlining nudges it further).
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private int SumRegionDirect(int top, int left, int bottom, int right)
    {
        var sum = 0;

        for (var row = top; row <= bottom; row++)
        for (var col = left; col <= right; col++)
            sum += matrix[row][col];

        return sum;
    }
}