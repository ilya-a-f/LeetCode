public class Solution
{
    public int MaxMoves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var cache = Array.ConvertAll(grid, _ => new int[n]);

        for (var i = 0; i < m; i++)
            cache[i] = new int[n];

        for (var col = n - 2; col >= 0; col--)
        for (var row = 0; row < m; row++)
        {
            GetMoves(row, col);
        }

        return cache.Max(row => row[0]);

        int GetMoves(int row, int col)
        {
            if (row - 1 >= 0 && grid[row - 1][col + 1] > grid[row][col])
                cache[row][col] = Math.Max(cache[row][col], 1 + GetCache(row - 1, col + 1));
            
            if (grid[row][col + 1] > grid[row][col])
                cache[row][col] = Math.Max(cache[row][col], 1 + GetCache(row + 0, col + 1));
            
            if (row + 1 < m && grid[row + 1][col + 1] > grid[row][col])
                cache[row][col] = Math.Max(cache[row][col], 1 + GetCache(row + 1, col + 1));

            return cache[row][col];
        }

        int GetValue(int row, int col) => grid[row][col];
        
        int GetCache(int row, int col) => cache[row][col];
    }
}