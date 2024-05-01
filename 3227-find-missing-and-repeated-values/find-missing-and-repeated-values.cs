public class Solution
{
    public int[] FindMissingAndRepeatedValues(int[][] grid)
    {
        var n = grid[0].Length;
        var elements = grid.SelectMany(row => row);
        var b = Enumerable.Range(1, n * n).Except(elements).First();
        var a = elements.Sum() + b - Enumerable.Range(1, n * n).Sum();

        return [a, b];
    }
}