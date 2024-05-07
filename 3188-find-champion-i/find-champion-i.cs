public class Solution
{
    public int FindChampion(int[][] grid) =>
        Enumerable.Range(0, grid.Length).First(i => grid[i].Count(c => c == 0) == 1);
}