public class Solution
{
    public IList<IList<int>> ShiftGrid(int[][] grid, int k)
    {
        var elements = grid.SelectMany(row => row).ToList();

        return elements
            .TakeLast(k % elements.Count)
            .Concat(elements.SkipLast(k % elements.Count))
            .Chunk(grid[0].Length)
            .ToList<IList<int>>();
    }
}