using static System.ArgumentOutOfRangeException;

public class Solution
{
    public int CountCornerRectangles(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var rows = grid
            .Select(BitRow.Create)
            .Where(row => row.PopCount() > 1)
            .ToArray();

        for (var i = 0; i < rows.Length - 1; i++)
        for (var j = i + 1; j < rows.Length; j++)
        {
            var and = rows[i] & rows[j];
            var popCount = and.PopCount();
            result += popCount-- * popCount / 2;
        }

        return result;
    }
}

public record struct BitRow(UInt128 Hi, UInt128 Lo)
{
    const int Size = 128;

    public int PopCount() =>
        (int)UInt128.PopCount(Hi) +
        (int)UInt128.PopCount(Lo);

    public static BitRow operator& (BitRow row1, BitRow row2) =>
        new BitRow(row1.Hi & row2.Hi, row1.Lo & row2.Lo);

    public static BitRow Create(int[] row)
    {
        ThrowIfGreaterThan(row.Length, Size * 2);

        var hi = UInt128.Zero;
        var lo = UInt128.Zero;

        for (var i = 0; i < row.Length; i++)
        {
            if (row[i] == 1 && i < Size)
                lo |= UInt128.One << i;

            if (row[i] == 1 && i >= Size)
                hi |= UInt128.One << i - Size;
        }

        return new BitRow(hi, lo);
    }
}