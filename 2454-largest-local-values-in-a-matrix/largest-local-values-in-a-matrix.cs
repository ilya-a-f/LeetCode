public class Solution
{
    public int[] delta = [-1, 0, 1];

    public int[][] LargestLocal(int[][] grid) =>
        Enumerable.Range(1, grid.Length - 2).Select(row =>
            Enumerable.Range(1, grid[0].Length - 2).Select(col =>
                delta.SelectMany(i => delta.Select(j => grid[row + i][col + j])).Max()
            ).ToArray()
       ).ToArray();
}