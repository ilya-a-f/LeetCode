public class Solution
{
    public int MaximumRows(int[][] matrix, int numSelect)
    {
        var maximumRows = 0;
        var n = matrix[0].Length;
        var rows = GetRows(matrix);
        var mask = (1 << numSelect) - 1;

        while (mask < (1 << n))
        {
            var coveredRows = 0;

            foreach (var row in rows)
            {
                if ((row & mask) == row)
                    coveredRows += 1;
            }

            maximumRows = Math.Max(maximumRows, coveredRows);

            // Gosper's hack:
            var c = mask & -mask;
            var r = mask + c;
            mask = (((r ^ mask) >> 2) / c) | r;
        }

        return maximumRows;
    }

    static int[] GetRows(int[][] matrix)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;
        var rows = new int[m];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            rows[i] |= matrix[i][j] << j;
        }

        return rows;
    }
}