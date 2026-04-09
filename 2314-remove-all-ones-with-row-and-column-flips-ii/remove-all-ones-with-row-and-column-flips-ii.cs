public class Solution
{
    public int RemoveOnes(int[][] grid)
    {
        var initial = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var masks = new int[m * n];
        var rowMasks = CalcRowMasks();
        var colMasks = CalcColMasks();

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            initial |= grid[i][j] << i * n + j;
            masks[i * n + j] = rowMasks[i] | colMasks[j];
        }

        // DP over bitmask subsets: dp[state] = min operations to clear all 1s in state
        var dp = new int[1 << m * n];
        Array.Fill(dp, int.MaxValue);
        dp[0] = 0;

        // Ascending order guarantees dp[next] is always resolved before dp[state],
        // because next = state & ~mask is a strict numeric subset of state (next < state)
        for (var state = 1; state < (1 << m * n); state++)
        {
            if ((state & initial) != state) continue; // skip states unreachable from initial

            for (var mask = state; mask != 0; mask = mask & (mask - 1))
            {
                var z = int.TrailingZeroCount(mask);
                var next = state & ~masks[z]; // clear the full row and column of cell z
                dp[state] = Math.Min(dp[state], dp[next] + 1);
            }
        }

        return dp[initial];

        int[] CalcRowMasks()
        {
            var rowMask = (1 << n) - 1; // bit-trick: n consecutive 1-bits, replaces O(n) loop
            var rowMasks = new int[m];
            for (var row = 0; row < m; row++)
                rowMasks[row] = rowMask << n * row;
            return rowMasks;
        }

        int[] CalcColMasks()
        {
            var colMask = 0;
            for (var row = 0; row < m; row++)
                colMask |= 1 << n * row;
            var colMasks = new int[n];
            for (var col = 0; col < n; col++)
                colMasks[col] = colMask << col;
            return colMasks;
        }
    }
}