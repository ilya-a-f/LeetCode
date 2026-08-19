public class NumMatrix
{
    private int[][] matrix;
    private int[][] blockSum; // NEW: precomputed sum per block, replaces per-cell local prefix sums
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

        // Allocate one running total per block instead of transforming every cell into a local prefix sum
        blockSum = new int[mBlock][];
        for (var i = 0; i < mBlock; i++)
            blockSum[i] = new int[nBlock];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
            blockSum[row / mSqrt][col / nSqrt] += matrix[row][col]; // O(1) accumulation per cell, raw values kept untouched
    }

    public void Update(int row, int col, int val)
    {
        var delta = val - matrix[row][col]; // O(1): no need to rebuild local prefix sum via Get()
        matrix[row][col] = val;
        blockSum[row / mSqrt][col / nSqrt] += delta; // O(1) block total adjustment (was O(sqrt(m)*sqrt(n)) loop)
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
            var (rowStart, rowEnd) = RowBlock(i);
            var (colStart, colEnd) = ColBlock(j);

            if (rowStart >= row1 && rowEnd <= row2 && colStart >= col1 && colEnd <= col2)
            {
                // Block fully inside the query rectangle: reuse the cached total in O(1)
                result += blockSum[i][j];
            }
            else
            {
                // Block only partially overlaps: sum just the intersecting cells directly
                var top = Math.Max(row1, rowStart);
                var bottom = Math.Min(row2, rowEnd);
                var left = Math.Max(col1, colStart);
                var right = Math.Min(col2, colEnd);

                for (var r = top; r <= bottom; r++)
                for (var c = left; c <= right; c++)
                    result += matrix[r][c];
            }
        }

        return result;
    }

    (int Start, int End) RowBlock(int i)
    {
        var start = i * mSqrt;
        var end = Math.Min(m - 1, start + mSqrt - 1);
        return (start, end);
    }

    (int Start, int End) ColBlock(int j)
    {
        var start = j * nSqrt;
        var end = Math.Min(n - 1, start + nSqrt - 1);
        return (start, end);
    }
}