public class Solution
{
    public int ProjectionArea(int[][] grid) =>
        grid.Select(r => r.Count(v => v != 0)).Sum() +
        grid.Select(r => r.Max()).Sum() +
        grid.First().Select((_, c) => grid.Max(r => r[c])).Sum();
}