public class Solution
{
    public int[][] LargestLocal(int[][] grid) =>
        Enumerable.Range(1, grid.Length - 2).Select(row =>
            Enumerable.Range(1, grid[0].Length - 2).Select(col =>
                Enumerable.Range(-1, 3).SelectMany(i =>
                    Enumerable.Range(-1, 3).Select(j =>
                        grid[row + i][col + j]
                    )
                ).Max()
            ).ToArray()
        ).ToArray();
}