public class Solution
{
    public int FindChampion(int[][] grid) =>
        Enumerable.Range(0, grid.Length).MaxBy(i => grid[i].Sum());
}