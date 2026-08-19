public class NumMatrix
{
    private int[][] matrix;
    private Block[][] blocks;
    private int m, mSqrt, mBlock;
    private int n, nSqrt, nBlock;

    public record struct Block(
        int[][] Matrix,
        int RowStart, int RowEnd,
        int ColStart, int ColEnd)
    {
        public int Get(int row, int col) =>
            row >= RowStart && row <= RowEnd &&
            col >= ColStart && col <= ColEnd ?
            Matrix[row][col] : 0;

        public int Sum(int row1, int col1, int row2, int col2)
        {
            row1 = int.Clamp(row1, RowStart, RowEnd);
            col1 = int.Clamp(col1, ColStart, ColEnd);
            row2 = int.Clamp(row2, RowStart, RowEnd);
            col2 = int.Clamp(col2, ColStart, ColEnd);

            return
                + Get(row1 - 1, col1 - 1)
                - Get(row1 - 1, col2)
                - Get(row2, col1 - 1)
                + Get(row2, col2);
        }
    }

    public Block GetBlock(int row, int col)
    {
        var (i, j) = (row / mSqrt, col / nSqrt);
        return blocks[i][j];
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
        this.blocks = new Block[mBlock][];

        for (var i = 0; i < mBlock; i++)            
        for (var j = 0; j < nBlock; j++)
        {
            blocks[i] ??= new Block[nBlock];

            var rowStart = i * mSqrt;
            var rowEnd = Math.Min(m - 1, rowStart + mSqrt - 1);

            var colStart = j * nSqrt;
            var colEnd = Math.Min(n - 1, colStart + nSqrt - 1);

            blocks[i][j] = new Block(
                matrix,
                rowStart, rowEnd,
                colStart, colEnd);
        }

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var block = GetBlock(row, col);
            matrix[row][col] -= block.Get(row - 1, col - 1);
            matrix[row][col] += block.Get(row - 1, col);
            matrix[row][col] += block.Get(row, col - 1);
        }
    }

    public void Update(int row, int col, int val)
    {
        var block = GetBlock(row, col);

        var delta = val
            - block.Get(row - 1, col - 1)
            + block.Get(row - 1, col)
            + block.Get(row, col - 1)
            - block.Get(row, col);
        
        for (var r = row; r <= block.RowEnd; r++)
        for (var c = col; c <= block.ColEnd; c++)
            matrix[r][c] += delta;
    }

    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var (i1, i2) = (row1 / mSqrt, row2 / mSqrt);
        var (j1, j2) = (col1 / nSqrt, col2 / nSqrt);

        var sum = 0;

        for (var i = i1; i <= i2; i++)
        for (var j = j1; j <= j2; j++)
        {
            sum += blocks[i][j].Sum(row1, col1, row2, col2);
        }

        return sum;
    }
}