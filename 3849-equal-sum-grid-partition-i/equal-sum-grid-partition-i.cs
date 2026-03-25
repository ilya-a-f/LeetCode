public class Solution
{
    public bool CanPartitionGrid(int[][] grid)
    {
        var total = 0L;
        var m = grid.Length;
        var n = grid[0].Length;
        var rows = new long[m];
        var cols = new long[n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            rows[i] += grid[i][j];
            cols[j] += grid[i][j];
            total += grid[i][j];
        }

        return CheckPartition(rows, total)
            || CheckPartition(cols, total);

        static bool CheckPartition(long[] nums, long total)
        {
            foreach (var num in nums)
            {
                if ((total -= 2 * num) == 0)
                    return true;
            }

            return false;
        }
    }
}