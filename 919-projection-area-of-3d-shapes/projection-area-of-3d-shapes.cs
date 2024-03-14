public class Solution
{
    public int ProjectionArea(int[][] grid) =>
        grid.Sum(r => r.Count(c => c != 0)) +
        grid.Sum(r => r.Max()) +
        Enumerable.Range(0, grid[0].Length).Sum(c => grid.Max(r => r[c]));
}