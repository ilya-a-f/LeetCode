public class Solution
{
    public int KthLargestValue(int[][] matrix, int k)
    {
        var max = 0;
        var m = matrix.Length;
        var n = matrix[0].Length;

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            matrix[i][j] ^= Get(i - 1, j);
            matrix[i][j] ^= Get(i, j - 1);
            matrix[i][j] ^= Get(i - 1, j - 1);
            max = Math.Max(matrix[i][j], max);
        }

        var left = 0;
        var right = max;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CountGreaterOrEqual(mid) < k)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return right;

        int CountGreaterOrEqual(int val)
        {
            var count = 0;

            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
            {
                if (matrix[i][j] >= val)
                    count++;
            }

            return count;
        }

        int Get(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            matrix[row][col] : 0;
    }
}