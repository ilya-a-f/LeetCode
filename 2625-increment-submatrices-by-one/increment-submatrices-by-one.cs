public class Solution
{
    public int[][] RangeAddQueries(int n, int[][] queries)
    {
        var mat = new int[n][];

        for (var i = 0; i < n; i++)
            mat[i] = new int[n];

        foreach (var q in queries)
        {
            var row1 = q[0];
            var col1 = q[1];
            var row2 = q[2];
            var col2 = q[3];

            mat[row1][col1] += 1;

            if (row2 + 1 < n)
                mat[row2 + 1][col1] -= 1;

            if (col2 + 1 < n)
                mat[row1][col2 + 1] -= 1;

            if (row2 + 1 < n && col2 + 1 < n)
                mat[row2 + 1][col2 + 1] += 1;
        }

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            if (i > 0)
                mat[i][j] += mat[i - 1][j];

            if (j > 0)
                mat[i][j] += mat[i][j - 1];

            if (i > 0 && j > 0)
                mat[i][j] -= mat[i - 1][j - 1];
        }

        return mat;
    }
}