using static System.Runtime.InteropServices.MemoryMarshal;

public class Solution
{
    public int EqualPairs(int[][] grid)
    {
        var result = 0;
        var n = grid.Length;
        var buffer = new int[n];

        Dictionary<int[], int> counter = new(RowComparer);

        foreach (var row in grid)
            counter[row] = counter.GetValueOrDefault(row) + 1;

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