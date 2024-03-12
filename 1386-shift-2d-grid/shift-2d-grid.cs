public class Solution
{
    public IList<IList<int>> ShiftGrid(int[][] grid, int k) => grid
        .SelectMany(row => row)
        .Concat(grid.SelectMany(row => row))
        .Skip(grid.Length * grid[0].Length - k % (grid.Length * grid[0].Length))
        .Take(grid.Length * grid[0].Length)
        .Chunk(grid[0].Length)
        .ToList<IList<int>>();
}