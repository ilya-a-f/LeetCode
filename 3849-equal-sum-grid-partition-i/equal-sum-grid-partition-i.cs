public class Solution
{
    public bool CanPartitionGrid(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var rows = new long[m];
        var cols = new long[n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
        {
            rows[i] += grid[i][j];
            cols[j] += grid[i][j];
        }

        return CheckPartition(rows)
            || CheckPartition(cols);

        bool CheckPartition(long[] arr)
        {
            var sum = arr.Sum();

            for (var i = 0; i < arr.Length; i++)
            {
                if ((sum -= arr[i] * 2) == 0)
                    return true;
            }

            return false;
        }
    }
}