public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var grid = new int[1 << n][];

        for (var r = 0; r < 1 << n; r++)
        {
            grid[r] ??= new int[1 << n];

            for (var c = 0; c < 1 << n; c++)
            {
                for (var i = 0; i < n; i++)
                {
                    var bits = (r >> i & 1, c >> i & 1) switch
                    {
                        (0, 0) => 0b11,
                        (0, 1) => 0b00,
                        (1, 0) => 0b10,
                        (1, 1) => 0b01,
                    };

                    grid[r][c] |= bits << i * 2;
                }
            }
        }

        return grid;
    }
}