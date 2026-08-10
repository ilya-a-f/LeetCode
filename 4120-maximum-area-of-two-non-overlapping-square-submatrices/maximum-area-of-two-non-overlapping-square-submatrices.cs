public class Solution
{
    public int MaxArea(int[][] mat)
    {
        var area = 0;
        var m = mat.Length;
        var n = mat[0].Length;
        var maxSide = Math.Min(m, n);

        Span<int> minRow = stackalloc int[maxSide + 1];
        Span<int> maxRow = stackalloc int[maxSide + 1];
        Span<int> minCol = stackalloc int[maxSide + 1];
        Span<int> maxCol = stackalloc int[maxSide + 1];

        minRow.Fill(int.MaxValue);
        maxRow.Fill(int.MinValue);
        minCol.Fill(int.MaxValue);
        maxCol.Fill(int.MinValue);

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (mat[row][col] == 0)
                continue;

            // maximal square dp
            var side = Get(row - 1, col - 1);
            side = Math.Min(side, Get(row, col - 1));
            side = Math.Min(side, Get(row - 1, col));
            mat[row][col] = side += 1;

            // boundaries of 'side'-sized squares
            minRow[side] = Math.Min(row, minRow[side]);
            maxRow[side] = Math.Max(row, maxRow[side]);
            minCol[side] = Math.Min(col, minCol[side]);
            maxCol[side] = Math.Max(col, maxCol[side]);

            // non-overlapping check
            if (maxRow[side] - minRow[side] >= side ||
                maxCol[side] - minCol[side] >= side)
                area = Math.Max(area, side * side);
        }

        return area;

        int Get(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            mat[row][col] : 0;
    }
}