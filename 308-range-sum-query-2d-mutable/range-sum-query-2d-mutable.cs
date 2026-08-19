public class NumMatrix
{
    private int[][] matrix;
    private int m, mSqrt, mBlock;
    private int n, nSqrt, nBlock;

    int Get(int row, int col,
        int rowStart, int colStart) =>
        row >= rowStart && col >= colStart ?
        matrix[row][col] : 0;
    
    (int Index, int Start, int End) RowBlock(int row)
    {
        var i = row / mSqrt;
        var rowStart = i * mSqrt;
        var rowEnd = Math.Min(m - 1, rowStart + mSqrt - 1);
        return (i, rowStart, rowEnd);
    }

    (int Index, int Start, int End) ColBlock(int col)
    {
        var j = col / nSqrt;
        var colStart = j * nSqrt;
        var colEnd = Math.Min(n - 1, colStart + nSqrt - 1);
        return (j, colStart, colEnd);
    }

    public NumMatrix(int[][] matrix)
    {
        this.matrix = matrix;
        this.m = matrix.Length;
        this.n = matrix[0].Length;
        this.mSqrt = (int)Math.Sqrt(m);
        this.nSqrt = (int)Math.Sqrt(n);
        this.mBlock = (m + mSqrt - 1) / mSqrt;
        this.nBlock = (n + nSqrt - 1) / nSqrt;

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var (i, rowStart, _) = RowBlock(row);
            var (j, colStart, _) = ColBlock(col);

            matrix[row][col] -= Get(row - 1, col - 1, rowStart, colStart);
            matrix[row][col] += Get(row - 1, col, rowStart, colStart);
            matrix[row][col] += Get(row, col - 1, rowStart, colStart);
        }
    }

    public void Update(int row, int col, int val)
    {
        var (i, rowStart, rowEnd) = RowBlock(row);
        var (j, colStart, colEnd) = ColBlock(col);

        var delta = val
            - Get(row - 1, col - 1, rowStart, colStart)
            + Get(row - 1, col, rowStart, colStart)
            + Get(row, col - 1, rowStart, colStart)
            - Get(row, col, rowStart, colStart);

        for (var r = row; r <= rowEnd; r++)
        for (var c = col; c <= colEnd; c++)
            matrix[r][c] += delta;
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
            var rowEnd = Math.Min(m - 1, rowStart + mSqrt - 1);

            var colStart = j * nSqrt;
            var colEnd = Math.Min(n - 1, colStart + nSqrt - 1);

            var top = int.Clamp(row1, rowStart, rowEnd);
            var left = int.Clamp(col1, colStart, colEnd);
            var right = int.Clamp(col2, colStart, colEnd);
            var bottom = int.Clamp(row2, rowStart, rowEnd);

            result +=
                + Get(bottom, right, rowStart, colStart)
                - Get(top - 1, right, rowStart, colStart)
                - Get(bottom, left - 1, rowStart, colStart)
                + Get(top - 1, left - 1, rowStart, colStart);
        }

        return result;
    }
}