public class Solution
{
    public int MaxMoves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var cache = Array.ConvertAll(grid, _ => new int[n]);
        var result = 0;

        for (var col = n - 2; col >= 0; col--)
        for (var row = 0; row < m; row++)
        {
            if (row - 1 >= 0 && grid[row - 1][col + 1] > grid[row][col])
                cache[row][col] = Math.Max(cache[row][col], 1 + cache[row - 1][col + 1]);
            
            if (grid[row][col + 1] > grid[row][col])
                cache[row][col] = Math.Max(cache[row][col], 1 + cache[row][col + 1]);
            
            if (row + 1 < m && grid[row + 1][col + 1] > grid[row][col])
                cache[row][col] = Math.Max(cache[row][col], 1 + cache[row + 1][col + 1]);
        }

        foreach (var row in cache)
            Console.WriteLine(string.Join(",", row));

        return cache.Max(row => row[0]);
    }
}