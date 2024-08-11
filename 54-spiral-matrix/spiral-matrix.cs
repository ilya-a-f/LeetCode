public class Solution
{
    public IList<int> SpiralOrder(int[][] matrix)
    {
        var result = new List<int>();
        int row_start = 0, row_end = matrix.Length - 1;
        int col_start = 0, col_end = matrix[0].Length - 1;

        while (true)
        {
            for(var col = col_start; col <= col_end; col++)
                result.Add(matrix[row_start][col]);

            if (++row_start > row_end)
                break;

            for(var row = row_start; row <= row_end; row++)
                result.Add(matrix[row][col_end]);

            if (--col_end < col_start)
                break;
            
            for (var col = col_end; col >= col_start; col--)
                result.Add(matrix[row_end][col]);

            if (--row_end < row_start)
                break;

            for (var row = row_end; row >= row_start; row--)
                result.Add(matrix[row][col_start]);
            
            if (++col_start > col_end)
                break;
        }

        return result;        
    }
}