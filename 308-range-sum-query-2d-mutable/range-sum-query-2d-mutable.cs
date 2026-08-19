public class NumMatrix
{
    int[][] prefixSum;
    Block[] rowBlocks;
    Block[] colBlocks;
    int m, rowsPerBlock;
    int n, colsPerBlock;

    record struct Block(int Start, int End)
    {
        public int Clamp(int row) => int.Clamp(row, Start, End);
    };

    public NumMatrix(int[][] matrix)
    {
        this.prefixSum = matrix;
        this.m = prefixSum.Length;
        this.n = prefixSum[0].Length;
        this.rowsPerBlock = (int)Math.Sqrt(m);
        this.colsPerBlock = (int)Math.Sqrt(n);
        this.rowBlocks = new Block[(int)Math.Ceiling(1.0 * m / rowsPerBlock)];
        this.colBlocks = new Block[(int)Math.Ceiling(1.0 * n / colsPerBlock)];

        InitRowBlocks();
        InitColBlocks();
        InitPrefixSum();
    }

    void InitRowBlocks()
    {
        for (var bi = 0; bi < rowBlocks.Length; bi++)
        {
            var start = bi * rowsPerBlock;
            var end = start + rowsPerBlock - 1;
            var endClamped = Math.Min(end, m - 1);
            rowBlocks[bi] = new (start, endClamped);
        }
    }

    void InitColBlocks()
    {
        for (var bj = 0; bj < colBlocks.Length; bj++)
        {
            var start = bj * colsPerBlock;
            var end = start + colsPerBlock - 1;
            var endClamped = Math.Min(end, n - 1);
            colBlocks[bj] = new (start, endClamped);
        }
    }

    void InitPrefixSum()
    {
        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var bi = row / rowsPerBlock;
            var bj = col / colsPerBlock;

            prefixSum[row][col] -= PrefixAt(bi, bj, row - 1, col - 1);
            prefixSum[row][col] += PrefixAt(bi, bj, row - 1, col);
            prefixSum[row][col] += PrefixAt(bi, bj, row, col - 1);
        }
    }

    public void Update(int row, int col, int val)
    {
        var bi = row / rowsPerBlock;
        var bj = col / colsPerBlock;

        var delta = val
            - PrefixAt(bi, bj, row - 1, col - 1)
            + PrefixAt(bi, bj, row - 1, col)
            + PrefixAt(bi, bj, row, col - 1)
            - PrefixAt(bi, bj, row, col);

        for (var r = row; r <= rowBlocks[bi].End; r++)
        for (var c = col; c <= colBlocks[bj].End; c++)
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
        for (var bj = bj1; bj <= bj2; bj++)
        {
            var top = rowBlocks[bi].Clamp(row1);
            var left = colBlocks[bj].Clamp(col1);
            var right = colBlocks[bj].Clamp(col2);
            var bottom = rowBlocks[bi].Clamp(row2);

            sum +=
                + PrefixAt(bi, bj, bottom, right)
                - PrefixAt(bi, bj, top - 1, right)
                - PrefixAt(bi, bj, bottom, left - 1)
                + PrefixAt(bi, bj, top - 1, left - 1);
        }

        return sum;
    }

    int PrefixAt(int bi, int bj, int row, int col) =>
        row >= rowBlocks[bi].Start &&
        col >= colBlocks[bj].Start ?
        prefixSum[row][col] : 0;
}