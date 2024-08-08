public class Solution
{
    public int[][] SpiralMatrixIII(int rows, int cols, int rStart, int cStart) =>
        GenerateRowsAndCols(rStart, cStart)
            .Prepend([rStart, cStart])
            .Where(p => p[0] >= 0 && p[0] < rows)
            .Where(p => p[1] >= 0 && p[1] < cols)
            .Take(rows * cols)
            .ToArray();

    private static int[][] dir = [[0, 1], [1, 0], [0, -1], [-1, 0]];

    private IEnumerable<int[]> GenerateRowsAndCols(int row, int col)
    {
        for (var step = 0; step < int.MaxValue; step++)
        for (var i = 0; i <= step / 2; i++)
        {
            row += dir[step % 4][0];
            col += dir[step % 4][1];
            yield return [row, col];
        }
    }
}