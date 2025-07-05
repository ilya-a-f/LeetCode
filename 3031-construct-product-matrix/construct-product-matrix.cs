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

        for (var i = 0; i < m * n; i++)
        {
            var j = m * n - i - 1;
            result[i / m][i % m] *= prefix;
            result[i / m][i % m] %= Modulo;
            result[j / m][j % m] *= suffix;
            result[j / m][j % m] %= Modulo;

            prefix *= grid[i / m][i % m] % Modulo;
            suffix *= grid[j / m][j % m] % Modulo;
            suffix %= Modulo;
            prefix %= Modulo;
        }

        return result;
    }
}