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
            if (matrix[i][j] != 0)
                rows[i] |= 1 << j;
        }

        for (var mask = 0; mask < 1 << n; mask++)
        {
            if (int.PopCount(mask) != numSelect)
                continue;
            
            var current = 0;
            
            for (var row = 0; row < m; row++)
            {
                if ((rows[row] & mask) == rows[row])
                    current++;
            }

            result = Math.Max(result, current);
        }

        return result;
    }
}