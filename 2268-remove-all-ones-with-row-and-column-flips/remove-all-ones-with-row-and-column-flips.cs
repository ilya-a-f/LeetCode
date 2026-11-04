public class Solution
{
    public bool RemoveOnes(int[][] grid) => grid.All(r =>
        r.Zip(grid[0], (a, b) => a ^ b).Sum()
            % grid[0].Length == 0);
}