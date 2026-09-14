public class Solution
{
    public int[][] CyclicShift(int n, int[][] grid, int[] rowShift, int[] colShift)
    {
        var result = new int[n][];

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        {
            var r = (i + colShift[j]) % n;
            var c = (j + rowShift[r]) % n;

            result[i]  ??= new int[n];
            result[i][j] = grid[r][c];
        }

        return result;
    }
}