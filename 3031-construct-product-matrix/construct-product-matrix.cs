public class Solution
{
    public const int Modulo = 12345;

    public int[][] ConstructProductMatrix(int[][] grid)
    {
        var prefix = 1;
        var suffix = 1;
        var n = grid.Length;
        var m = grid[0].Length;

        var result = new int[n][];
        for (var i = 0; i < n; i++)
        {
            result[i] = new int[m];
            Array.Fill(result[i], 1);
        }

        for (var i = 0; i < n; i++)
        for (var j = 0; j < m; j++)
        {
            result[i][j] *= prefix;
            result[i][j] %= Modulo;
            prefix *= grid[i][j] % Modulo;
            prefix %= Modulo;
        }

        for (var i = 1; i <= n; i++)
        for (var j = 1; j <= m; j++)
        {
            result[^i][^j] *= suffix;
            result[^i][^j] %= Modulo;
            suffix *= grid[^i][^j] % Modulo;
            suffix %= Modulo;
        }

        return result;
    }
}