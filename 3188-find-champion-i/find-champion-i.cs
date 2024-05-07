public class Solution
{
    public int FindChampion(int[][] grid) =>
        Enumerable.Range(0, grid.Length)
            .First(i => grid[i].Where((_, j) => i != j).All(c => c == 1));
}