public class Solution
{
    public int MinCost(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        var costs = new HashSet<int>[n];
        costs[0] = new([grid[0][0]]);

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            if (r == 0 && c == 0)
                continue;

            var left = c > 0 ? costs[c - 1] : [];
            var top  = r > 0 ? costs[c    ] : [];

            costs[c] = new();
            costs[c].UnionWith(left.Select(l => l ^ grid[r][c]));
            costs[c].UnionWith(top .Select(t => t ^ grid[r][c]));
        }

        return costs[n - 1].Min();
    }
}