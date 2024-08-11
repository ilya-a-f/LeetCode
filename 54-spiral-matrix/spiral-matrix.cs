public class Solution
{
    private enum Dir { Right, Down, Left, Up};

    public IList<int> SpiralOrder(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;
        var result = new int[m * n];

        int rowLo = 0, rowHi = m - 1;
        int colLo = 0, colHi = n - 1;

        for (int i = 0, step = 0; i < m * n; step++)
        {
            i = (Dir)(step % 4) switch
            {
                Dir.Right => ScanRow(rowLo++, colLo, colHi, i),
                Dir.Down  => ScanCol(colHi--, rowLo, rowHi, i),
                Dir.Left  => ScanRow(rowHi--, colHi, colLo, i),
                Dir.Up    => ScanCol(colLo++, rowHi, rowLo, i),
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

            for (var row = from; row != to + delta; row += delta)
                result[i++] = matrix[row][col];

            return i;
        }
    }
}