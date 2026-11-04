public class Solution
{
    public bool RemoveOnes(int[][] grid) =>
        grid.All(row => grid[0].Zip(row).Sum(p =>
            p.First ^ p.Second) % grid[0].Length == 0);
}