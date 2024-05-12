public class Solution
{
    public int[][] LargestLocal(int[][] grid)
    {
        var n = grid.Length - 2;
        var max = Enumerable.Range(0, n).Select(_ => new int[n]).ToArray();

        for (var i = 0; i < n; i++)
        for (var j = 0; j < n; j++)
        for (var x = 0; x < 3; x++)
        for (var y = 0; y < 3; y++)
            if (max[i][j] < grid[i + x][j + y])
                max[i][j] = grid[i + x][j + y];

        return max;
    }
}