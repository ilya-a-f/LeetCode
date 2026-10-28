public class Solution
{
    public int MinCost(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        var costs = new HashSet<int>[m, n];
        costs[0, 0] = new([grid[0][0]]);

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            costs[r, c] ??= new();

            var left = c > 0 ? costs[r, c - 1] : [];
            var top  = r > 0 ? costs[r - 1, c] : [];

            foreach (var prev in left)
                costs[r, c].Add(prev ^ grid[r][c]);

            foreach (var prev in top)
                costs[r, c].Add(prev ^ grid[r][c]);
        }

        return costs[m - 1, n - 1].Min();
    }
}