public class Solution
{
    static readonly int[][] dir = [[0, 1], [1, 0], [0, -1], [-1, 0]];

    public int[][] GenerateMatrix(int n)
    {
        var matrix = Enumerable.Range(0, n)
            .Select(_ => new int[n])
            .ToArray();

        var row = 0;
        var col = -1;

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