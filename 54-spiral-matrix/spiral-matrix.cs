public class Solution
{
    public IList<int> SpiralOrder(int[][] matrix)
    {
        var rowLo = 0;
        var colLo = 0;
        var rowHi = matrix.Length - 1;
        var colHi = matrix[0].Length - 1;
        var result = new List<int>();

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
            var step = to > from ? +1 : -1;

            for (var col = from; col != to + step; col += step)
                result.Add(matrix[row][col]);
        }

        void ScanCol(int col, int rowBeg, int rowEnd)
        {
            var step = rowEnd > rowBeg ? +1 : -1;

            for(var row = rowBeg; row != rowEnd + step; row += step)
                result.Add(matrix[row][col]);
        }
    }
}