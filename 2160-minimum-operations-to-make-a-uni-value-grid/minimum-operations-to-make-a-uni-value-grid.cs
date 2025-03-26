public class Solution
{
    public int MinOperations(int[][] grid, int x)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var mid = grid.SelectMany(row => row).Order().ElementAt(m * n / 2);
        var rem = grid[0][0] % x;
        var result = 0;

        foreach (var row in grid)
        foreach (var num in row)
        {
            if (num % x != rem)
                return -1;

            result += Math.Abs(num - mid) / x;
        }

        return result;
    }
}