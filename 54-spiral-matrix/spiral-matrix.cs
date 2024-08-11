public class Solution
{
    public IList<int> SpiralOrder(int[][] matrix)
    {
        int rowLo = 0, rowHi = matrix.Length - 1;
        int colLo = 0, colHi = matrix[0].Length - 1;
        var result = new List<int>(matrix.Length * matrix[0].Length);

        while (true)
        {
            ScanRow(rowLo, colLo, colHi);

            if (++rowLo > rowHi)
                break;

            ScanCol(colHi, rowLo, rowHi);

            if (--colHi < colLo)
                break;

            ScanRow(rowHi, colHi, colLo);

            if (--rowHi < rowLo)
                break;

            ScanCol(colLo, rowHi, rowLo);

            if (++colLo > colHi)
                break;
        }

        return result;

        void ScanRow(int row, int from, int to)
        {
            var step = from < to ? +1 : -1;

            for (var col = from; col != to + step; col += step)
                result.Add(matrix[row][col]);
        }

        void ScanCol(int col, int from, int to)
        {
            var step = from < to ? +1 : -1;

            for(var row = from; row != to + step; row += step)
                result.Add(matrix[row][col]);
        }
    }
}