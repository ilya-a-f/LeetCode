public class Solution
{
    public int CountNegatives(int[][] grid)
    {
        var result = 0;
        var col = grid[0].Length;

        foreach (var row in grid)
        {
            while (col > 0 && row[col - 1] < 0)
            {
                col -= 1;
            }

            result += row.Length - col;
        }

        return result;
    }
}