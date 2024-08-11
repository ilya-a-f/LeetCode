public class Solution
{
    public IList<int> SpiralOrder(int[][] matrix)
    {
        var row_start = 0;
        var col_start = 0;
        var row_end = matrix.Length - 1;
        var col_end = matrix[0].Length - 1;
        var result = new List<int>();

        while (true)
        {
            ScanRow(row_start, col_start, col_end);

            if (++row_start > row_end)
                break;
            
            ScanCol(col_end, row_start, row_end);

            if (--col_end < col_start)
                break;
            
            ScanRow(row_end, col_end, col_start);

            if (--row_end < row_start)
                break;

            ScanCol(col_start, row_end, row_start);
            
            if (++col_start > col_end)
                break;
        }

        return result;

        void ScanRow(int row, int colBeg, int colEnd)
        {
            var step = colEnd > colBeg ? +1 : -1;

            for (var col = colBeg; col != colEnd + step; col += step)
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