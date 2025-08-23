public class Solution
{
    public int MinimumSum(int[][] grid)
    {
        var result = Scan(grid);

        for (var i = 1; i <= 3; i++)
        {
            grid = Transpose(grid);
            result = Math.Min(result, Scan(grid));
        }

        return result;        

        int Scan(int[][] grid)
        {
            var rows = grid.Length;
            var cols = grid[0].Length;
            var result = int.MaxValue;

            for (var s = 0; s < rows; s++)
            {
                var area1 = MinimumArea(grid, 0, s, 0, cols);

                for (var r = s; r < rows; r++)
                {
                    var area2 = MinimumArea(grid, s, r, 0, cols);
                    var area3 = MinimumArea(grid, r, rows, 0, cols);
                    result = Math.Min(result, area1 + area2 + area3);
                }

                for (var c = 0; c < cols; c++)
                {
                    var area2 = MinimumArea(grid, s, rows, 0, c);
                    var area3 = MinimumArea(grid, s, rows, c, cols);
                    result = Math.Min(result, area1 + area2 + area3);
                }
            }

            return result;
        }

        int MinimumArea(int[][] grid, int rowBeg, int rowEnd, int colBeg, int colEnd)
        {
            if (rowBeg == rowEnd || colBeg == colEnd)
                return 0;

            var (rowMin, colMin) = (rowEnd, colEnd);
            var (rowMax, colMax) = (rowBeg, colBeg);

            for (var row = rowBeg; row < rowEnd; row++)
            for (var col = colBeg; col < colEnd; col++)
            {
                if (grid[row][col] == 1)
                {
                    rowMin = Math.Min(rowMin, row);
                    colMin = Math.Min(colMin, col);
                    rowMax = Math.Max(rowMax, row);
                    colMax = Math.Max(colMax, col);
                }
            }

            var height = rowMax - rowMin + 1;
            var width  = colMax - colMin + 1;
            return Math.Max(height * width, 0);
        }

        int[][] Transpose(int[][] grid)
        {
            var rows = grid.Length;
            var cols = grid[0].Length;

            var transposed = new int[cols][];
            foreach (ref var row in transposed.AsSpan())
                row = new int[rows];
            
            for (var i = 0; i < rows; i++)
            for (var j = 0; j < cols; j++)
            {
                transposed[j][rows - i - 1] = grid[i][j];
            }

            return transposed;
        }
    }
}