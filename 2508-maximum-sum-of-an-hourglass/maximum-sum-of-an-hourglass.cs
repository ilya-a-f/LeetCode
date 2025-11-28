public class Solution
{
    public int MaxSum(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;

        for (var i = 1; i < m - 1; i++)
        for (var j = 1; j < n - 1; j++)
        {
            var sum =
                + grid[i - 1][j - 1]
                + grid[i - 1][j    ]
                + grid[i - 1][j + 1]
                + grid[i    ][j    ]
                + grid[i + 1][j - 1]
                + grid[i + 1][j    ]
                + grid[i + 1][j + 1];

            result = Math.Max(result, sum);
        }

        return result;
    }
}