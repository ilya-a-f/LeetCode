public class Solution
{
    public IList<IList<int>> ShiftGrid(int[][] grid, int k)
    {        
        var m = grid.Length;
        var n = grid[0].Length;
        k %= m * n;

        IEnumerable<int> EnumerateElements()
        {
            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
                yield return grid[i][j];
        }

        var elements = EnumerateElements().ToList();

        return elements
            .TakeLast(k)
            .Concat(elements.SkipLast(k))
            .Chunk(n)
            .Cast<IList<int>>()
            .ToList();
    }
}