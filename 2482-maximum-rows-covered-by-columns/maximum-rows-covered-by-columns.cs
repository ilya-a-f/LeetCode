public class Solution
{
    public int MaximumRows(int[][] matrix, int numSelect)
    {
        var result = 0;
        var n = matrix[0].Length;
        var rows = GetRows(matrix);
        var mask = (1 << numSelect) - 1;

        while (mask < (1 << n))
        {
            var covered = 0;

            foreach (var row in rows)
            {
                if ((row & mask) == row)
                    covered += 1;
            }

            result = Math.Max(result, covered);
            NextPopCount(ref mask);
        }

        return result;
    }

    static void NextPopCount(ref int mask)
    {
        // Gosper's Hack
        var c = mask & -mask;
        var r = mask + c;
        mask = (((r ^ mask) >> 2) / c) | r;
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