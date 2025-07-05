public class Solution
{
    public const int Modulo = 12345;

    public int[][] ConstructProductMatrix(int[][] grid)
    {
        var n = grid.Length;
        var m = grid[0].Length;
        var product = new int[n][];

        for (var i = 0; i < n; i++)
        {
            product[i] = new int[m];
            Array.Fill(product[i], 1);
        }

        var prefix = 1;
        for (var i = 0; i < n; i++)
        for (var j = 0; j < m; j++)
            Process(i, j, ref prefix);

        var suffix = 1;
        for (var i = n - 1; i >= 0; i--)
        for (var j = m - 1; j >= 0; j--)
            Process(i, j, ref suffix);

        return product;

        void Process(int row, int col, ref int affix)
        {
            product[row][col] *= affix;
            product[row][col] %= Modulo;
            affix *= grid[row][col] % Modulo;
            affix %= Modulo;
        }
    }
}