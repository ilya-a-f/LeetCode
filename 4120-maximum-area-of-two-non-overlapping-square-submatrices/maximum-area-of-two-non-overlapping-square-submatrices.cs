public class Solution
{
    public int MaxArea(int[][] mat)
    {
        var result = 0;
        var m = mat.Length;
        var n = mat[0].Length;
        var maxSide = Math.Min(m, n);

        Span<int> minRow = stackalloc int[maxSide + 1];
        Span<int> maxRow = stackalloc int[maxSide + 1];
        Span<int> minCol = stackalloc int[maxSide + 1];
        Span<int> maxCol = stackalloc int[maxSide + 1];

        minRow.Fill(int.MaxValue);
        minCol.Fill(int.MaxValue);
        maxRow.Fill(int.MinValue);
        maxCol.Fill(int.MinValue);

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (mat[row][col] == 0)
                continue;

            // maximal square dp
            var side = mat.Get(row - 1, col - 1);
            side = Math.Min(side, mat.Get(row, col - 1));
            side = Math.Min(side, mat.Get(row - 1, col));
            mat[row][col] = side += 1;

            // boundaries of 'side' size squares
            minRow[side] = Math.Min(row, minRow[side]);
            maxRow[side] = Math.Max(row, maxRow[side]);
            minCol[side] = Math.Min(col, minCol[side]);
            maxCol[side] = Math.Max(col, maxCol[side]);

            // non-overlapping check
            if (minRow[side] + side <= maxRow[side] ||
                minCol[side] + side <= maxCol[side])
                result = Math.Max(result, side * side);
        }

        return result;
    }
}

public static class Extensions
{
    public static int Get(this int[][] mat, int row, int col) =>
        col >= 0 && col < mat[0].Length &&
        row >= 0 && row < mat.Length ?
        mat[row][col] : 0;
}