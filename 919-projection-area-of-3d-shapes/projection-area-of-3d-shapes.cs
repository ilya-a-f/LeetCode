public class Solution
{
    public int ProjectionArea(int[][] grid) =>
        grid.SelectMany(r => r).Count(v => v != 0) +
        grid.Select(r => r.Max()).Sum() +
        grid.Select((_, c) => grid.Max(r => r[c])).Sum();
}