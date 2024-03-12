public class Solution
{
    public IList<IList<int>> ShiftGrid(int[][] grid, int k)
    {        
        var m = grid.Length;
        var n = grid[0].Length;
        k = k % (m * n);

        return EnumerateElements()
            .TakeLast(k)
            .Concat(EnumerateElements().SkipLast(k))
            .Chunk(n)
            .Cast<IList<int>>()
            .ToList();

        IEnumerable<int> EnumerateElements()
        {
            for (var i = 0; i < m; i++)
            for (var j = 0; j < n; j++)
                yield return grid[i][j];
        }
    }
}