public class Solution
{
    public int[][] GenerateMatrix(int n)
    {
        var matrix = Array.ConvertAll(new int[n], _ => new int[n]);
        var (row, col, dr, dc) = (0, -1, 0, 1);

        for (int i = 0; i < n * n;)
        {
            if (row + dr >= 0 && row + dr < n &&
                col + dc >= 0 && col + dc < n &&
                matrix[row +  dr][col +  dc] == 0)
                matrix[row += dr][col += dc] = ++i;
            else
                (dr, dc) = (dc, -dr);
        }

        return matrix;
    }
}