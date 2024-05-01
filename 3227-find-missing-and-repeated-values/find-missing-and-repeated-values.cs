public class Solution
{
    public int[] FindMissingAndRepeatedValues(int[][] grid)
    {
        var n = grid[0].Length;
        var freq = new Dictionary<int, int>(n * n);

        foreach (var el in grid.SelectMany(row => row))
            freq[el] = freq.GetValueOrDefault(el) + 1;

        var a = 0;
        var b = 0;

        for (var i = 1; i <= n * n; i++)
        {
            var count = freq.GetValueOrDefault(i);
            a = count == 2 ? i : a;
            b = count == 0 ? i : b;
        }

        return [a, b];
    }
}