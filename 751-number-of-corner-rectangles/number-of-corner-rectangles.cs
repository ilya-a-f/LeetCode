public class Solution
{
    record struct Row(UInt128 Hi, UInt128 Lo)
    {
        public int PopCount() =>
            (int)UInt128.PopCount(Hi) +
            (int)UInt128.PopCount(Lo);
        
        public static Row operator& (Row row1, Row row2) =>
            new Row(row1.Hi & row2.Hi, row1.Lo & row2.Lo);

        public static Row Create(int[] row)
        {
            const int size = 128;
            var hi = UInt128.Zero;
            var lo = UInt128.Zero;

            for (var i = 0; i < row.Length; i++)
            {
                if (row[i] == 1 && i < size)
                    lo |= UInt128.One << i;
                
                if (row[i] == 1 && i >= size)
                    hi |= UInt128.One << i - size;
            }

            return new Row(hi, lo);
        }
    }

    public int CountCornerRectangles(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        var rows = Array.ConvertAll(grid, Row.Create);

        for (var i = 0; i < m - 1; i++)
        for (var j = i + 1; j < m; j++)
        {
            var and = rows[i] & rows[j];
            var popCount = and.PopCount();
            result += popCount * (popCount - 1) / 2;
        }

        return result;
    }
}