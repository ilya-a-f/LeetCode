public class Solution
{
    public int ProjectionArea(int[][] grid) =>
        grid.Sum(r => r.Count(c => c != 0)) +
        grid.Sum(r => r.Max()) +
        grid[0].Select((_, c) => grid.Max(r => r[c])).Sum();
}