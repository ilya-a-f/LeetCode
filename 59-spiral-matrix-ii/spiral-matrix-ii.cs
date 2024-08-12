public class Solution
{
    static int[][] dir = [[0, 1], [1, 0], [0, -1], [-1, 0]];

    public int[][] GenerateMatrix(int n)
    {
        var (row, col) = (0, -1);
        var matrix = Array.ConvertAll(new int[n], _ => new int[n]);

        for (int i = 0, step = 0; i < n * n; step++)
        {
            var dr = dir[step % 4][0];
            var dc = dir[step % 4][1];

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