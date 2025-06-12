public class Solution
{
    public int MinimumArea(int[][] grid)
    {
        var rmin = int.MaxValue;
        var rmax = int.MinValue;
        var cmin = int.MaxValue;
        var cmax = int.MinValue;

        for (var r = 0; r < grid.Length; r++)
        for (var c = 0; c < grid[0].Length; c++)
        {
            if (grid[r][c] == 1)
            {
                rmin = Math.Min(rmin, r);
                rmax = Math.Max(rmax, r);
                cmin = Math.Min(cmin, c);
                cmax = Math.Max(cmax, c);
            }
        }

        var height = rmax - rmin + 1;
        var length = cmax - cmin + 1;
        return height * length;
    }
}