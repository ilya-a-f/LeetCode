public class NumMatrix
{
    private int[][] prefixSum;
    private int m, rowsPerBlock;
    private int n, colsPerBlock;

    public NumMatrix(int[][] matrix)
    {
        this.prefixSum = matrix;
        this.m = prefixSum.Length;
        this.n = prefixSum[0].Length;
        this.rowsPerBlock = (int)Math.Sqrt(m);
        this.colsPerBlock = (int)Math.Sqrt(n);

        for (var row = 0; row < m; row++)
        {
            var (rowStart, rowEnd) = RowBlock(row / rowsPerBlock);
        
            for (var col = 0; col < n; col++)
            {
                var (colStart, colEnd) = ColBlock(col / colsPerBlock);

                prefixSum[row][col] -= PrefixAt(rowStart, colStart, row - 1, col - 1);
                prefixSum[row][col] += PrefixAt(rowStart, colStart, row - 1, col);
                prefixSum[row][col] += PrefixAt(rowStart, colStart, row, col - 1);
            }
        }
    }

    public void Update(int row, int col, int val)
    {
        var (rowStart, rowEnd) = RowBlock(row / rowsPerBlock);
        var (colStart, colEnd) = ColBlock(col / colsPerBlock);

        var delta = val
            - PrefixAt(rowStart, colStart, row - 1, col - 1)
            + PrefixAt(rowStart, colStart, row - 1, col)
            + PrefixAt(rowStart, colStart, row, col - 1)
            - PrefixAt(rowStart, colStart, row, col);

        for (var r = row; r <= rowEnd; r++)
        for (var c = col; c <= colEnd; c++)
            prefixSum[r][c] += delta;
    }

    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var sum = 0;
        var bi1 = row1 / rowsPerBlock;
        var bj1 = col1 / colsPerBlock;
        var bi2 = row2 / rowsPerBlock;
        var bj2 = col2 / colsPerBlock;

        for (var bi = bi1; bi <= bi2; bi++)
        {
            var (rowStart, rowEnd) = RowBlock(bi);
            var top = int.Clamp(row1, rowStart, rowEnd);
            var bottom = int.Clamp(row2, rowStart, rowEnd);
        
            for (var bj = bj1; bj <= bj2; bj++)
            {
                var (colStart, colEnd) = ColBlock(bj);
                var left = int.Clamp(col1, colStart, colEnd);
                var right = int.Clamp(col2, colStart, colEnd);

                sum +=
                    + PrefixAt(rowStart, colStart, bottom, right)
                    - PrefixAt(rowStart, colStart, top - 1, right)
                    - PrefixAt(rowStart, colStart, bottom, left - 1)
                    + PrefixAt(rowStart, colStart, top - 1, left - 1);
            }
        }

        return sum;
    }

    int PrefixAt(int rowStart, int colStart, int row, int col) =>
        row >= rowStart && col >= colStart ? prefixSum[row][col] : 0;

    (int Start, int End) RowBlock(int i)
    {
        var start = i * rowsPerBlock;
        var end = start + rowsPerBlock - 1;
        return (start, Math.Min(end, m - 1));
    }

    (int Start, int End) ColBlock(int j)
    {
        var start = j * colsPerBlock;
        var end = start + colsPerBlock - 1;
        return (start, Math.Min(end, n - 1));
    }
}