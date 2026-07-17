public class Solution
{
    public int MaximumRows(int[][] matrix, int numSelect)
    {
        var m = matrix.Length;
        var n = matrix[0].Length;
        var rows = new int[m];
        var result = 0;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            rows[i] |= matrix[i][j] << j;
        }

        var mask = (1 << numSelect) - 1;

        while (mask < (1 << n))
        {
            
            var current = 0;
            
            foreach (var row in rows)
            {
                if ((row & mask) == row)
                    current++;
            }

            result = Math.Max(result, current);

            // Gosper's hack:
            int c = mask & - mask;
            int r = mask + c;
            mask = (((r ^ mask) >> 2) / c) | r;
        }

        return result;
    }
}