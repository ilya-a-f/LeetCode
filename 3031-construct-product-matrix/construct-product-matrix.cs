public class Solution
{
    public const int Modulo = 12345;

    public int[][] ConstructProductMatrix(int[][] grid)
    {
        var n = grid.Length;
        var m = grid[0].Length;
        var size = m * n;
        var prefix = 1;
        var suffix = 1;
        var result = new int[size];
        Array.Fill(result, 1);

        for (var i = 0; i < size; i++)
        {
            var j = size - i - 1;
            result[i] *= prefix;
            result[i] %= Modulo;
            result[j] *= suffix;
            result[j] %= Modulo;

            prefix *= grid[i / m][i % m] % Modulo;
            suffix *= grid[j / m][j % m] % Modulo;
            suffix %= Modulo;
            prefix %= Modulo;
        }

        return result.Chunk(m).ToArray();
    }
}