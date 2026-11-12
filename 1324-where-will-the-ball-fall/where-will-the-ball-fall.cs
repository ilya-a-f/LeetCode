public class Solution
{
    public int[] FindBall(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var result = new int[n];

        for (var i = 0; i < n; i++)
            result[i] = i;

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (result[col] >= 0)
            {
                ref var curr = ref result[col];
                var currCell = grid[row][curr];
                curr += grid[row][curr];

                if (curr < 0 || curr >= n ||
                    grid[row][curr] != currCell)
                    result[col] = -1;
            }
        }

        return result;
    }
}