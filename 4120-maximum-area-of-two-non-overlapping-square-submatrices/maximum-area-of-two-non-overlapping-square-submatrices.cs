public class Solution
{
    public int MaxArea(int[][] mat)
    {
        var buckets = BuildMaxSquareDP(mat);

        var (minRow, minCol) = (int.MaxValue, int.MaxValue);
        var (maxRow, maxCol) = (int.MinValue, int.MinValue);

        for (var side = buckets.Length - 1; side >= 0; side--)
        {
            if (buckets[side] == null)
                continue;

            foreach (var (row, col) in buckets[side])
            {
                minRow = Math.Min(minRow, row - side);
                minCol = Math.Min(minCol, col - side);
                maxRow = Math.Max(maxRow, row);
                maxCol = Math.Max(maxCol, col);
            }

            if (maxRow - side - minRow >= side ||
                maxCol - side - minCol >= side)
                return side * side;
        }

        return 0;
    }

    static List<(int, int)>[] BuildMaxSquareDP(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var dp = new int[m, n];
        var maxSide = Math.Min(m, n);
        var buckets = new List<(int, int)>[maxSide + 1];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (mat[row][col] == 1)
            {
                var side = DP(row - 1, col - 1);
                side = Math.Min(side, DP(row, col - 1));
                side = Math.Min(side, DP(row - 1, col));
                side = dp[row, col] = side + 1;

                buckets[side] ??= new List<(int, int)>();
                buckets[side].Add((row, col));
            }
        }

        return buckets;

        int DP(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            dp[row, col] : 0;
    }
}