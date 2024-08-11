public class Solution
{
    public IList<int> SpiralOrder(int[][] matrix)
    {
        var result = new List<int>();
        int row_start = 0, row_end = matrix.Length - 1;
        int col_start = 0, col_end = matrix[0].Length - 1;

        while (row_start <= row_end && col_start <= col_end)
        {
            //Console.WriteLine($"{row_start}-{row_end} {col_start}-{col_end}");
            //Console.WriteLine("=1");
            for(var col = col_start; col <= col_end; col++)
            {
                var val = matrix[row_start][col];
                //Console.WriteLine(val);
                result.Add(val);
            }

            if (++row_start > row_end)
                break;

            //Console.WriteLine("=2");
            for(var row = row_start; row <= row_end; row++)
            {
                var val = matrix[row][col_end];
                //Console.WriteLine(val);
                result.Add(val);
            }

            if (--col_end < col_start)
                break;
            
            //Console.WriteLine($"=3 {col_end} {col_start}");
            for (var col = col_end; col >= col_start; col--)
            {
                var val = matrix[row_end][col];
                //Console.WriteLine($"{row_end} {col} = val");
                result.Add(val);
            }

            row_end -= 1;

            //Console.WriteLine("=4");
            for (var row = row_end; row >= row_start; row--)
            {
                var val = matrix[row][col_start];
                //Console.WriteLine(val);
                result.Add(val);
            }
            
            col_start += 1;
        }

        return result;        
    }
}