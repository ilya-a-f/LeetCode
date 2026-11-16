using static System.Runtime.InteropServices.MemoryMarshal;

public class Solution
{
    public int EqualPairs(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var buffer = new int[n];

        var counter = grid
            .CountBy(row => row, RowComparer)
            .ToDictionary(RowComparer);

        for (var col = 0; col < n; col++)
        {
            for (var row = 0; row < n; row++)
                buffer[row] = grid[row][col];

            result += counter.GetValueOrDefault(buffer);
        }

        return result;
    }

    static readonly IEqualityComparer<int[]> RowComparer =
        EqualityComparer<int[]>.Create(
            (a, b) => a.SequenceEqual(b),
            a =>
            {
                var hashCode = new HashCode();
                hashCode.AddBytes(AsBytes(a));
                return hashCode.ToHashCode();
            });
}