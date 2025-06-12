public class Solution
{
    public int MinimumArea(int[][] grid)
    {
        var (rMin, cMin) = (int.MaxValue, int.MaxValue);
        var (rMax, cMax) = (int.MinValue, int.MinValue);

        for (var c = 0; c < grid[0].Length; c++)
        for (var r = 0; r < grid.Length; r++)
        {
            if (grid[r][c] == 1)
            {
                rMin = Math.Min(rMin, r);
                cMin = Math.Min(cMin, c);
                rMax = Math.Max(rMax, r);
                cMax = Math.Max(cMax, c);
            }
        }

        var height = rMax - rMin + 1;
        var length = cMax - cMin + 1;
        return height * length;
    }
}