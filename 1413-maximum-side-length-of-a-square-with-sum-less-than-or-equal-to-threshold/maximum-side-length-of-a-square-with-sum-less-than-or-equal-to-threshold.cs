public class Solution
{
    public int MaxSideLength(int[][] mat, int threshold)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var psums = CalcPrefixSums();

        var left = 0;
        var right = Math.Min(m, n);

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckSideLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        int[,] CalcPrefixSums()
        {
            var psums = new int[m + 1, n + 1];

            for (var i = 1; i <= m; i++)
            for (var j = 1; j <= n; j++)
            {
                psums[i, j] =
                    + mat  [i - 1][j - 1]
                    + psums[i    , j - 1]
                    + psums[i - 1, j    ]
                    - psums[i - 1, j - 1];
            }

            return psums;
        }

        bool CheckSideLength(int length)
        {
            for (var i = 0; i <= m - length; i++)
            for (var j = 0; j <= n - length; j++)
                if (SumOfSquare(i, j, length) <= threshold)
                    return true;

            return false;
        }

        int SumOfSquare(int i, int j, int length) =>
            + psums[i + length, j + length]
            - psums[i, j + length]
            - psums[i + length, j]
            + psums[i, j];
    }
}