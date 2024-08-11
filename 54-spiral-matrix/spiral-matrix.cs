public class Solution
{
    public IList<int> SpiralOrder(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;
        var result = new int[m * n];

        int rowLo = 0, rowHi = m - 1;
        int colLo = 0, colHi = n - 1;

        for (int i = 0, step = 0; i < m * n; step++)
        {
            i = (step % 4) switch
            {
                0 => ScanRow(rowLo++, colLo, colHi, i), // top row left-to-right
                1 => ScanCol(colHi--, rowLo, rowHi, i), // right col top-to-bottom
                2 => ScanRow(rowHi--, colHi, colLo, i), // bottom row right-to-left
                3 => ScanCol(colLo++, rowHi, rowLo, i), // left col bottom-to-top
            };
        }

        return result;

        int ScanRow(int row, int from, int to, int i)
        {
            var delta = from < to ? +1 : -1;

            for (var col = from; col != to + delta; col += delta)
                result[i++] = matrix[row][col];

            return i;
        }

        int ScanCol(int col, int from, int to, int i)
        {
            var delta = from < to ? +1 : -1;

            for(var row = from; row != to + delta; row += delta)
                result[i++] = matrix[row][col];

            return i;
        }
    }
}