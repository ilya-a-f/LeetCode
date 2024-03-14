public class Solution
{
    public int ProjectionArea(int[][] grid) =>
        grid.Sum(r => r.Count(v => v != 0)) +
        grid.Sum(r => r.Max()) +
        grid.First().Select((_, c) => grid.Max(r => r[c])).Sum();
}