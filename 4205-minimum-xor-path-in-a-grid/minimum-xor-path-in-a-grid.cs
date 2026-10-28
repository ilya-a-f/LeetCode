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

            if (c > 0)
            {
                foreach (var prev in paths[r, c - 1])
                    paths[r, c].Add(prev ^ grid[r][c]);
            }

            if (r > 0)
            {
                foreach (var prev in paths[r - 1, c])
                    paths[r, c].Add(prev ^ grid[r][c]);
            }
        }

        return paths[m - 1, n - 1].Min();
    }
}