public class Solution
{
    public int RegionsBySlashes(string[] grid)
    {
        var result = 0;
        var matrix = BuildMatrix(grid);

        for (var i = 0; i < matrix.Length; i++)
        for (var j = 0; j < matrix.Length; j++)
        {
            result += matrix[i][j] ? 0 : 1;
            FillRegion(matrix, i, j);
        }

        return result;
    }

    private void FillRegion(BitArray[] matrix, int i, int j)
    {
        if (i < 0 || i >= matrix.Length ||
            j < 0 || j >= matrix.Length ||
            matrix[i][j])
            return;

        matrix[i][j] = true;
        FillRegion(matrix, i - 1, j);
        FillRegion(matrix, i + 1, j);
        FillRegion(matrix, i, j - 1);
        FillRegion(matrix, i, j + 1);
    }

    private BitArray[] BuildMatrix(string[] grid)
    {
        var matrix = new BitArray[3 * grid.Length];
        foreach (ref var row in matrix.AsSpan())
            row = new BitArray(3 * grid.Length);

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
}