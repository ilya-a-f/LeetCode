public class Solution
{
    public int MaxMoves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var cache = new int[m][];

        for (var i = 0; i < m; i++)
        {
            cache[i] = new int[n];
            Array.Fill(cache[i], -1);
        }

        for (var col = n - 1; col >= 0; col--)
        for (var row = 0; row < m; row++)
        {
            GetMoves(row, col);
        }

        return cache.Max(row => row[0]);

        int GetMoves(int row, int col)
        {
            if (cache[row][col] != -1)
                return cache[row][col];

            if (!IsValid(row, col))
                return cache[row][col] = 0;

            var result = 0;

            if (GetValue(row - 1, col + 1) > grid[row][col])
                result = Math.Max(result, 1 + GetCache(row - 1, col + 1));
            
            if (GetValue(row + 0, col + 1) > grid[row][col])
                result = Math.Max(result, 1 + GetCache(row + 0, col + 1));
            
            if (GetValue(row + 1, col + 1) > grid[row][col])
                result = Math.Max(result, 1 + GetCache(row + 1, col + 1));

            return cache[row][col] = result;
        }

        bool IsValid(int row, int col) =>
            row >= 0 && row < m && col >= 0 && col < n;

        int GetValue(int row, int col) =>
            IsValid(row, col) ? grid[row][col] : int.MinValue;
        
        int GetCache(int row, int col) =>
            IsValid(row, col) ? cache[row][col] : 0;
    }
}