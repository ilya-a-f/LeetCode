public class Solution
{
    Dictionary<(int r, int c), int> cache = new();

    public int MaxMoves(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        return Enumerable.Range(0, m).Max(row => GetMoves(row, col: 0));

        int GetMoves(int row, int col)
        {
            if (cache.TryGetValue((row, col), out var moves))
                return moves;

            //Console.Write($"Checking row={row} col={col}...");

            if (!IsValid(row, col))
            {
                //Console.WriteLine("not valid");
                return 0;
            }

            var m1 = GetMoves(row - 1, col + 1);
            var m2 = GetMoves(row + 0, col + 1);
            var m3 = GetMoves(row + 1, col + 1);

            var v1 = GetValue(row - 1, col + 1);
            var v2 = GetValue(row + 0, col + 1);
            var v3 = GetValue(row + 1, col + 1);

            var result = 0;
            if (v1 > grid[row][col])
                result = Math.Max(result, m1 + 1);
            
            if (v2 > grid[row][col])
                result = Math.Max(result, m2 + 1);
            
            if (v3 > grid[row][col])
                result = Math.Max(result, m3 + 1);
            
            //Console.WriteLine(result);
            return cache[(row, col)] = result;
        }

        bool IsValid(int row, int col) =>
            row >= 0 && row < m && col >= 0 && col < n;

        int GetValue(int row, int col) =>
            IsValid(row, col) ? grid[row][col] : int.MinValue;
    }
}