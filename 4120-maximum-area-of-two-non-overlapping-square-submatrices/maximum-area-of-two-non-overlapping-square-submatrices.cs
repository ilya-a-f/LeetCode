public class Solution
{
    public int MaxArea(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var maxSide = Math.Min(m, n);
        var dp = BuildMaxSquareDP(mat);

        // Track bounding box per dp value — avoids repeated full scans in binary search
        var minRowByDp = new int[maxSide + 1];
        var maxRowByDp = new int[maxSide + 1];
        var minColByDp = new int[maxSide + 1];
        var maxColByDp = new int[maxSide + 1];
        var hasCell = new bool[maxSide + 1];

        Array.Fill(minRowByDp, int.MaxValue);
        Array.Fill(minColByDp, int.MaxValue);
        Array.Fill(maxRowByDp, int.MinValue);
        Array.Fill(maxColByDp, int.MinValue);

        // Single pass: record min/max row/col for each dp value
        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var v = dp[row][col];
            if (v == 0) continue;
            hasCell[v] = true;
            minRowByDp[v] = Math.Min(minRowByDp[v], row);
            maxRowByDp[v] = Math.Max(maxRowByDp[v], row);
            minColByDp[v] = Math.Min(minColByDp[v], col);
            maxColByDp[v] = Math.Max(maxColByDp[v], col);
        }

        // Accumulate bounding box from largest side downward — replaces binary search
        var (minRow, minCol) = (int.MaxValue, int.MaxValue);
        var (maxRow, maxCol) = (int.MinValue, int.MinValue);

        for (var side = maxSide; side >= 1; side--)
        {
            if (hasCell[side])
            {
                minRow = Math.Min(minRow, minRowByDp[side]);
                maxRow = Math.Max(maxRow, maxRowByDp[side]);
                minCol = Math.Min(minCol, minColByDp[side]);
                maxCol = Math.Max(maxCol, maxColByDp[side]);
            }

            if (minRow == int.MaxValue) continue;

            // Bounding box spans enough in one dimension for two non-overlapping squares
            if (minRow + side <= maxRow || minCol + side <= maxCol)
                return side * side;
        }

        return 0;
    }

    int[][] BuildMaxSquareDP(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var dp = new int[m][];

        for (var row = 0; row < m; row++)
        {
            dp[row] = new int[n]; // Allocate once per row, not per cell
            for (var col = 0; col < n; col++)
            {
                if (mat[row][col] != 1)
                    continue;

                var side = DP(row - 1, col - 1);
                side = Math.Min(side, DP(row, col - 1));
                side = Math.Min(side, DP(row - 1, col));
                dp[row][col] = side + 1;
            }
        }

        return dp;

        int DP(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            dp[row][col] : 0;
    }
}