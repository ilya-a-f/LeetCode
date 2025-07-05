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
            Do(i, ref prefix);
            Do(j, ref suffix);
        }

        return result;

        void Do(int index, ref int affex)
        {
            var value = grid[index / m][index % m];
            result[index / m][index % m] *= affex;
            result[index / m][index % m] %= Modulo;
            affex *= value % Modulo;
            affex %= Modulo;
        }
    }
}