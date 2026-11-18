public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var size = 1 << n;
        var grid = new int[size][];

        for (var row = 0; row < size; row++)
        for (var col = 0; col < size; col++)
        {
            grid[row] ??= new int[size];

            for (var i = 0; i < n; i++)
            {
                var rowBit = row >> i & 1;
                var colBit = col >> i & 1;
                var bits = (colBit << 1) | (rowBit ^ colBit);
                grid[row][col] |= (bits ^ 0b11) << (i << 1);
            }
        }

        return grid;
    }
}