public class Solution
{
    public int MaxArea(int[][] mat)
    {
        var result = 0;
        var m = mat.Length;
        var n = mat[0].Length;
        var dp = new int[m, n];
        var maxSide = Math.Min(m, n);

        var minRow = new int[maxSide + 1];
        var maxRow = new int[maxSide + 1];
        var minCol = new int[maxSide + 1];
        var maxCol = new int[maxSide + 1];

        Array.Fill(minRow, int.MaxValue);
        Array.Fill(minCol, int.MaxValue);
        Array.Fill(maxRow, int.MinValue);
        Array.Fill(maxCol, int.MinValue);

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (mat[row][col] == 0)
                continue;

            // maximal square dp
            var side = DP(row - 1, col - 1);
            side = Math.Min(side, DP(row, col - 1));
            side = Math.Min(side, DP(row - 1, col));
            dp[row, col] = side += 1;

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

        int DP(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            dp[row, col] : 0;
    }
}