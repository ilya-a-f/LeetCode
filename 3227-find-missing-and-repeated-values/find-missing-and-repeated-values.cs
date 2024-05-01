public class Solution
{
    public int[] FindMissingAndRepeatedValues(int[][] grid)
    {
        var n = grid[0].Length;
        var f = new Dictionary<int, int>(n * n);

        foreach (var e in grid.SelectMany(r => r))
        {
            f[e] = f.GetValueOrDefault(e) + 1;
        }

        var a = 0;
        var b = 0;

        for (var i = 1; i <= n * n; i++)
        {
            var c = f.GetValueOrDefault(i);
            a = c == 2 ? i : a;
            b = c == 0 ? i : b;
        }

        return [a, b];
    }
}