public class Solution
{
    public bool RemoveOnes(int[][] grid) =>
        grid.All(row => row.Zip(grid[0]).Sum(p =>
            p.First ^ p.Second) % grid[0].Length == 0);
}