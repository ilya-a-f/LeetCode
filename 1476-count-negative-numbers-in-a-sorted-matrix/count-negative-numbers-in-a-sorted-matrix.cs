public class Solution
{
    public int CountNegatives(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var col = 0;
        var row = m - 1;
        var result = 0;

        while (col < n && row >= 0)
        {
            if (grid[row][col] < 0)
            {
                result += n - col;
                row -= 1;
            }
            else
            {
                col += 1;
            }
        }

        return result;
    }
}