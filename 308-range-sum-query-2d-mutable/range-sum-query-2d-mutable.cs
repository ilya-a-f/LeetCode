public class NumMatrix
{
    private int[][] matrix;
    private int[,] blockSum;
    private int m, rowsPerBlock;
    private int n, colsPerBlock;

    public NumMatrix(int[][] matrix)
    {
        this.matrix = matrix;
        this.m = matrix.Length;
        this.n = matrix[0].Length;
        this.rowsPerBlock = (int)Math.Sqrt(m);
        this.colsPerBlock = (int)Math.Sqrt(n);

        var blockSumRowSize = (m + rowsPerBlock - 1) / rowsPerBlock;
        var blockSumColSize = (n + colsPerBlock - 1) / colsPerBlock;
        this.blockSum = new int[blockSumRowSize, blockSumColSize];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var bi = row / rowsPerBlock;
            var bj = col / colsPerBlock;
            blockSum[bi, bj] += matrix[row][col];
        }
    }

    public void Update(int row, int col, int val)
    {
        var bi = row / rowsPerBlock;
        var bj = col / colsPerBlock;
        var prev = matrix[row][col];

        blockSum[bi, bj] -= prev;
        blockSum[bi, bj] += val;
        matrix[row][col] = val;
    }

    public int SumRegion(int row1, int col1, int row2, int col2)
    {
        var result = 0;
        var bi1 = row1 / rowsPerBlock;
        var bj1 = col1 / colsPerBlock;
        var bi2 = row2 / rowsPerBlock;
        var bj2 = col2 / colsPerBlock;

        for (var bi = bi1; bi <= bi2; bi++)
        for (var bj = bj1; bj <= bj2; bj++)
        {
            var rowStart = bi * rowsPerBlock;
            var colStart = bj * colsPerBlock;

            var rowEnd = Math.Min(m - 1, rowStart + rowsPerBlock - 1);
            var colEnd = Math.Min(n - 1, colStart + colsPerBlock - 1);

            if (row1 <= rowStart && rowEnd <= row2 &&
                col1 <= colStart && colEnd <= col2)
            {
                result += blockSum[bi, bj];
                continue;
            }

            var top = int.Clamp(row1, rowStart, rowEnd);
            var left = int.Clamp(col1, colStart, colEnd);
            var right = int.Clamp(col2, colStart, colEnd);
            var bottom = int.Clamp(row2, rowStart, rowEnd);

            for (var row = top; row <= bottom; row++)
            for (var col = left; col <= right; col++)
                result += matrix[row][col];
        }

        return result;
    }
}