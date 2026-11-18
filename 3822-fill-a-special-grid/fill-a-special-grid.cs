public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var size = 1 << n;
        var grid = new int[size][];

        for (var r = 0; r < size; r++)
        for (var c = 0; c < size; c++)
        {
            grid[r] ??= new int[size];

            for (var i = 0; i < n; i++)
            {
                var rowBit = r >> i & 1;
                var colBit = c >> i & 1;
                var bits = (colBit << 1) | (rowBit ^ colBit);
                grid[r][c] |= (bits ^ 0b11) << (i << 1);
            }
        }

        return grid;
    }
}