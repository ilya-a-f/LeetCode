public class Solution
{
    public int RegionsBySlashes(string[] grid)
    {
        /*
        if (!Array.TrueForAll(grid, row => row.Length == grid.Length))
            throw new InvalidOperationException();
        */

        var result = 0;
        var matrix = BuildMatrix(grid);

        for (var i = 0; i < matrix.Length; i++)
        for (var j = 0; j < matrix.Length; j++)
        {
            if (matrix[i][j] == false)
            {
                FillRegion(i, j, matrix);
                result += 1;
            }
        }

        return result;
    }

    private bool[][] BuildMatrix(string[] grid)
    {
        var matrix = new bool[grid.Length * 3][];

        for (var row = 0; row < matrix.Length; row++)
            matrix[row] = new bool[grid.Length * 3];

        for (var i = 0; i < grid.Length; i++)
        for (var j = 0; j < grid.Length; j++)
        {
            if (grid[i][j] == '/')
            {
                matrix[3 * i + 0][3 * j + 2] = true;
                matrix[3 * i + 1][3 * j + 1] = true;
                matrix[3 * i + 2][3 * j + 0] = true;
            }

            if (grid[i][j] == '\\')
            {
                matrix[3 * i + 0][3 * j + 0] = true;
                matrix[3 * i + 1][3 * j + 1] = true;
                matrix[3 * i + 2][3 * j + 2] = true;
            }
        }

        return matrix;
    }

    private void FillRegion(int i, int j, bool[][] matrix)
    {
        if (i >= 0 && i < matrix.Length &&
            j >= 0 && j < matrix.Length &&
            matrix[i][j] == false)
        {
            matrix[i][j] = true;
            FillRegion(i - 1, j, matrix);
            FillRegion(i + 1, j, matrix);
            FillRegion(i, j - 1, matrix);
            FillRegion(i, j + 1, matrix);
        }
    }
}