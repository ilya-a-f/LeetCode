using System;
using System.Collections.Generic;

public class Solution
{
    public int MaxArea(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var maxSide = Math.Min(m, n);
        var dp = BuildMaxSquareDP(mat);

        // Bucket every cell by its EXACT dp value (side length) so each cell
        // is visited only once overall, instead of re-scanned per binary-search step.
        var buckets = new List<(int row, int col)>[maxSide + 1];
        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            var side = dp[row, col];
            if (side > 0)
            {
                buckets[side] ??= new List<(int, int)>();
                buckets[side].Add((row, col));
            }
        }

        var (minRow, minCol) = (int.MaxValue, int.MaxValue);
        var (maxRow, maxCol) = (int.MinValue, int.MinValue);

        for (var side = maxSide; side >= 1; side--)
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
                return side * side; // first (largest) satisfying side found is the answer
        }

        return 0;
    }

    static int[,] BuildMaxSquareDP(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var dp = new int[m, n];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (mat[row][col] == 1)
            {
                var side = DP(row - 1, col - 1);
                side = Math.Min(side, DP(row, col - 1));
                side = Math.Min(side, DP(row - 1, col));
                dp[row, col] = side + 1;
            }
        }

        return dp;

        int DP(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            dp[row, col] : 0;
    }
}