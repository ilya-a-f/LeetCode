public class Solution
{
    static readonly int[][] dir = [[0, 1], [1, 0], [0, -1], [-1, 0]];

    public int[][] GenerateMatrix(int n)
    {
        var row = 0;
        var col = -1;
        var matrix = new int[n][];

        for (var r = 0; r < n; r++)
            matrix[r] = new int[n];

        for (int i = 0, step = 0; i < n * n; step++)
        {
            var dr = dir[step % dir.Length][0];
            var dc = dir[step % dir.Length][1];

            while (
                row + dr >= 0 && row + dr < n &&
                col + dc >= 0 && col + dc < n &&
                matrix[row + dr][col + dc] == 0)
            {
                row += dr;
                col += dc;
                matrix[row][col] = ++i;
            }
        }

        return matrix;
    }
}