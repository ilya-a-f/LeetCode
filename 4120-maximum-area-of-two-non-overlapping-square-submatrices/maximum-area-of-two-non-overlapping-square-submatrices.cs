public class Solution
{
    public int MaxArea(int[][] mat)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var dp = new int[m, n];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (mat[row][col] == 1)
            {
                var min = Get(row - 1, col - 1);
                min = Math.Min(min, Get(row, col - 1));
                min = Math.Min(min, Get(row - 1, col));
                dp[row, col] = min + 1;
            }
        }

        var left = 1;
        var right = Math.Min(m, n);

        while (left <= right)
        {
            var k = left + (right - left) / 2;
            if (Possible(k))
                left = k + 1;
            else
                right = k - 1;
        }

        return right * right;

        bool Possible(int k)
        {
            var (minRow, minCol) = (int.MaxValue, int.MaxValue);
            var (maxRow, maxCol) = (int.MinValue, int.MinValue);

            for (var row = 0; row < m; row++)
            for (var col = 0; col < n; col++)
            {
                if (dp[row, col] < k)
                    continue;

                minRow = Math.Min(minRow, row - dp[row, col]);
                minCol = Math.Min(minCol, col - dp[row, col]);
                maxRow = Math.Max(maxRow, row - k);
                maxCol = Math.Max(maxCol, col - k);

                if (maxRow - minRow >= k ||
                    maxCol - minCol >= k)
                    return true;
            }

            return false;
        }

        int Get(int row, int col) =>
            row >= 0 && row < m && col >= 0 && col < n ? dp[row, col] : 0;
    
    }
}