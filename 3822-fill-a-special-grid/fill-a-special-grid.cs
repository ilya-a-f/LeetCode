public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var grid = new int[1 << n][];
        var size = 1 << n;

        for (var r = 0; r < size; r++)
        for (var c = 0; c < size; c++)
        {
            var value = 0;
            grid[r] ??= new int[size];

            for (var i = 0; i < n; i++)
            {
                var bits = (r >> i & 1, c >> i & 1) switch
                {
                    (0, 0) => 0b11,
                    (0, 1) => 0b00,
                    (1, 0) => 0b10,
                    (1, 1) => 0b01,
                };

                value |= bits << i * 2;
            }

            grid[r][c] = value;
        }

        return grid;
    }
}