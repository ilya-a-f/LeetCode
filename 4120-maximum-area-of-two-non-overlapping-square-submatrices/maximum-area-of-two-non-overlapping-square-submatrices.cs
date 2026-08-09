public class Solution
{
    public int MaxArea(int[][] mat)
    {
        var left = 1;
        var m = mat.Length;
        var n = mat[0].Length;
        var right = Math.Min(m, n);
        var dp = BuildMaxSquareDP(mat);

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (IsPossible(dp, mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right * right;
    }

    static bool IsPossible(int[][] dp, int side)
    {
        var m = dp.Length;
        var n = dp[0].Length;

        var (minRow, minCol) = (int.MaxValue, int.MaxValue);
        var (maxRow, maxCol) = (int.MinValue, int.MinValue);

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (dp[row][col] < side)
                continue;

            minRow = Math.Min(minRow, row - dp[row][col]);
            minCol = Math.Min(minCol, col - dp[row][col]);
            maxRow = Math.Max(maxRow, row - side);
            maxCol = Math.Max(maxCol, col - side);

            if (maxRow - minRow >= side ||
                maxCol - minCol >= side)
                return true;
        }

        return false;
    }

    static int[][] BuildMaxSquareDP(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var dp = new int[m][];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            dp[row] ??= new int[n];

            if (mat[row][col] == 0)
                continue;
            
            var side = DP(row - 1, col - 1);
            side = Math.Min(side, DP(row, col - 1));
            side = Math.Min(side, DP(row - 1, col));
            dp[row][col] = side + 1;
        }

        return dp;

        int DP(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            dp[row][col] : 0;
    }
}