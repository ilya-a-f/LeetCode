using System.Runtime.CompilerServices;

public class Solution
{
    public const int Modulo = 12345;

    public int[][] ConstructProductMatrix(int[][] grid)
    {
        var prefix = 1;
        var suffix = 1;
        var n = grid.Length;
        var m = grid[0].Length;

        var product = new int[n][];
        for (var i = 0; i < n; i++)
        {
            product[i] = new int[m];
            Array.Fill(product[i], 1);
        }

        for (var i = 0; i < n; i++)
        for (var j = 0; j < m; j++)
        {
            prefix = Process(i, j, prefix);
        }

        for (var i = n - 1; i >= 0; i--)
        for (var j = m - 1; j >= 0; j--)
        {
            suffix = Process(i, j, suffix);
        }

        return product;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int Process(int row, int col, int affix)
        {
            product[row][col] *= affix;
            product[row][col] %= Modulo;
            affix *= grid[row][col] % Modulo;
            affix %= Modulo;
            return affix;
        }
    }
}