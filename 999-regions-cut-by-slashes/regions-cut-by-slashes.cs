public class Solution
{
    public int RegionsBySlashes(string[] grid)
    {
        var result = 0;
        var matrix = BuildMatrix(grid);

        for (var i = 0; i < matrix.Length; i++)
        for (var j = 0; j < matrix.Length; j++)
        {
            if (matrix[i][j] == 0)
            {
                result += 1;
                FillRegion(matrix, i, j);
            }
        }

        // PrintMatrix(matrix);
        return result;
    }

    private void PrintMatrix(byte[][] matrix)
    {
        foreach (var row in matrix)
        {
            foreach (var col in row)
                Console.Write(col);
            
            Console.WriteLine();
        }
    }

    private void FillRegion(byte[][] matrix, int i, int j)
    {
        if (i < 0 || i >= matrix.Length ||
            j < 0 || j >= matrix.Length ||
            matrix[i][j] == 1)
            return;
        
        matrix[i][j] = 1;        
        FillRegion(matrix, i - 1, j);
        FillRegion(matrix, i + 1, j);
        FillRegion(matrix, i, j - 1);
        FillRegion(matrix, i, j + 1);
    }

    private byte[][] BuildMatrix(string[] grid)
    {
        var n = grid.Length;
        var matrix = Enumerable.Range(0, 3 * n)
            .Select(_ => new byte[3 * n])
            .ToArray();

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            if (grid[i][j] == '/')
            {
                matrix[3 * i + 0][3 * j + 2] = 1;
                matrix[3 * i + 1][3 * j + 1] = 1;
                matrix[3 * i + 2][3 * j + 0] = 1;
            }

            if (grid[i][j] == '\\')
            {
                matrix[3 * i + 0][3 * j + 0] = 1;
                matrix[3 * i + 1][3 * j + 1] = 1;
                matrix[3 * i + 2][3 * j + 2] = 1;
            }
        }

        return matrix;
    }
}