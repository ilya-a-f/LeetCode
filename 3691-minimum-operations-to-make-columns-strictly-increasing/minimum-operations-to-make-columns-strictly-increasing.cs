public class Solution
{
    public int MinimumOperations(int[][] grid)
    {
        var result = 0;
        var m = grid.Length;
        var n = grid[0].Length;
        
        for (var i = 0; i < n; i++)
        {
            var prev = int.MinValue;

            foreach (var num in grid.Select(row => row[i]))
            {
                result += (prev = Math.Max(num, prev + 1)) - num;
            }
        }

        return result;
    }
}