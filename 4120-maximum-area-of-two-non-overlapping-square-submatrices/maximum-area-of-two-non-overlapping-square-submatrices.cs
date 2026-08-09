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
        {
            for (var col = 0; col < n; col++)
            {
                if (mat[row][col] == 0)
                    continue;

                // maximal square dp: eliminate local function overhead with a single bounds check
                var side = 0;
                if (row > 0 && col > 0)
                {
                    side = Math.Min(mat[row - 1][col - 1], Math.Min(mat[row][col - 1], mat[row - 1][col]));
                }
                mat[row][col] = side += 1;

                // boundaries of 'side' size squares
                minRow[side] = Math.Min(row, minRow[side]);
                maxRow[side] = Math.Max(row, maxRow[side]);
                minCol[side] = Math.Min(col, minCol[side]);
                maxCol[side] = Math.Max(col, maxCol[side]);

                // non-overlapping check: short-circuit if a smaller/equal area is being evaluated
                var area = side * side;
                if (area > result && 
                   (minRow[side] + side <= maxRow[side] || minCol[side] + side <= maxCol[side]))
                {
                    result = area;
                }
            }
        }

        return result;
    }
}