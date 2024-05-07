public class Solution
{
    public int FindChampion(int[][] grid) =>
        Enumerable.Range(0, grid.Length).First(i => grid[i].Sum() == grid.Length - 1);
}