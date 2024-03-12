public class Solution
{
    public IList<IList<int>> ShiftGrid(int[][] grid, int k)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        k %= m * n;

        return grid.SelectMany(row => row)
            .Concat(grid.SelectMany(row => row))
            .Skip(m * n - k)
            .Take(m * n)
            .Chunk(n)
            .ToList<IList<int>>();
    }
}