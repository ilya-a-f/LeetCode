public class Solution
{
    Dictionary<(int r, int c), int> cache = new();

    public int MaxMoves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var cache = new int[m][];

        foreach (ref var row in cache.AsSpan())
        {
            row = new int[n];
            Array.Fill(row, -1);
        }

        return Enumerable.Range(0, m).Max(row => GetMoves(row, col: 0));

        int GetMoves(int row, int col)
        {
            if (cache[row][col] != -1)
                return cache[row][col];

            if (!IsValid(row, col))
                return cache[row][col] = 0;

            var result = 0;

            if (GetValue(row - 1, col + 1) > grid[row][col])
                result = Math.Max(result, 1 + GetMoves(row - 1, col + 1));
            
            if (GetValue(row + 0, col + 1) > grid[row][col])
                result = Math.Max(result, 1 + GetMoves(row + 0, col + 1));
            
            if (GetValue(row + 1, col + 1) > grid[row][col])
                result = Math.Max(result, 1 + GetMoves(row + 1, col + 1));

            return cache[row][col] = result;
        }

        bool IsValid(int row, int col) =>
            row >= 0 && row < m && col >= 0 && col < n;

        int GetValue(int row, int col) =>
            IsValid(row, col) ? grid[row][col] : int.MinValue;
    }
}