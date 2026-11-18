public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var size = 1 << n;
        var grid = new int[size][];

        for (var r = 0; r < size; r++)
        {
            grid[r] = new int[size];
        for (var c = 0; c < size; c++)
        {
            //var value = 0;
            grid[r] ??= new int[size];

            for (var i = 0; i < n; i++)
            {
                var rowBit = r >> i & 1;
                var colBit = c >> i & 1;
                grid[r][c] |= (colBit ^ 1) << i + i + 1;
                grid[r][c] |= (rowBit ^ colBit ^ 1) << i + i;
                //value |= bits << i + i;
            }

            //grid[r][c] = value;
        }
        }

        return grid;
    }
}