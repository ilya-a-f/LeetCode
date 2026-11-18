public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var size = 1 << n;
        var grid = new int[size][];

        for (var row = 0; row < size; row++)
            grid[row] = new int[size];

        // Grow the grid level by level: the filled s x s top-left block is copied into the other 3 quadrants
        for (var s = 1; s < size; s <<= 1)
        {
            var area = s * s;

            for (var row = 0; row < s; row++)
            for (var col = 0; col < s; col++)
            {
                var value = grid[row][col];

                grid[row][col + s] = value;                  // top-right: +0
                grid[row + s][col + s] = value + area;       // bottom-right: +s^2
                grid[row + s][col] = value + 2 * area;       // bottom-left: +2*s^2
                grid[row][col] = value + 3 * area;           // top-left: +3*s^2 (in place, after value is read)
            }
        }

        return grid;
    }
}