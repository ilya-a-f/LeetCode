public class Solution
{
    public int MaxSideLength(int[][] mat, int threshold)
    {
        var m = mat.Length;
        var n = mat[0].Length;
        var psums = CalcPrefixSums();

        //for (var i = 0; i < psums.Length; i++)
            //Console.WriteLine(string.Join(", ", psums[i].Select(s => $"{s:D6}")));

        //Console.WriteLine(SumRegion(1, 4, 2, 5));
        //Console.WriteLine(CheckSideLength(2));
        //Console.WriteLine("=================");

        var left = 1;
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

        int[][] CalcPrefixSums()
        {
            var psums = Enumerable.Range(0, m + 1)
                .Select(_ => new int[n + 1])
                .ToArray();

            for (var i = 1; i <= m; i++)
            for (var j = 1; j <= n; j++)
            {
                psums[i][j] =   mat[i - 1][j - 1];
                psums[i][j] += psums[i    ][j - 1];
                psums[i][j] += psums[i - 1][j    ];
                psums[i][j] -= psums[i - 1][j - 1];
            }

            return psums;
        }

        bool CheckSideLength(int length)
        {
            for (var i = 0; i <= m - length; i++)
            for (var j = 0; j <= n - length; j++)
                if (SumRegion(i, j, i + length - 1, j + length - 1) <= threshold)
                    return true;

            return false;
        }

        int SumRegion(int row1, int col1, int row2, int col2)
        {
            var result = 0;
            result += psums[row2 + 1][col2 + 1];
            result -= psums[row1    ][col2 + 1];
            result -= psums[row2 + 1][col1    ];
            result += psums[row1    ][col1    ];
            return result;
        }
    }
}