public class Solution
{
    public int MinCost(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var costs = new HashSet<int>[n];

        for (var r = 0; r < m; r++)
        for (var c = 0; c < n; c++)
        {
            var top  = r > 0 ? costs[c - 0] : [];
            var left = c > 0 ? costs[c - 1] : [];
            var curr = grid[r][c];
            costs[c] = new(top.Count + left.Count);

            if (r == 0 && c == 0)
                costs[c].Add(curr);

            foreach (var prev in left)
                costs[c].Add(prev ^ curr);

            foreach (var prev in top)
                costs[c].Add(prev ^ curr);
        }

        return costs[n - 1].Min();
    }
}