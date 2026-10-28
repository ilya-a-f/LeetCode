public class Solution
{
    public int MinCost(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        var paths = new HashSet<int>[m, n];
        paths[0, 0] = new([grid[0][0]]);

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            paths[r, c] ??= new();

            var left = c > 0 ? paths[r, c - 1] : new();
            var top = r > 0 ? paths[r - 1, c] : new();

            foreach (var prev in left)
                paths[r, c].Add(prev ^ grid[r][c]);

            foreach (var prev in top)
                paths[r, c].Add(prev ^ grid[r][c]);
        }

        return paths[m - 1, n - 1].Min();
    }
}