public class Solution
{
    public int CountNegatives(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var col = n;
        var result = 0;

        for (var row = 0; row < m; row++)
        {
            while (col - 1 >= 0 && grid[row][col - 1] < 0)
            {
                col -= 1;
                Console.WriteLine(col);
            }

            result += n - col;
        }

        return result;
    }
}