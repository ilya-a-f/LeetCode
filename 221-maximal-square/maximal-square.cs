public class Solution
{
    public int MaximalSquare(char[][] matrix)
    {
        var result = 0;
        var m = matrix.Length;
        var n = matrix[0].Length;
        var lengths = new int[m, n];

        for (var row = 0; row < m; row++)
        for (var col = 0; col < n; col++)
        {
            if (matrix[row][col] == '0')
                continue;

            var len = Len(row - 1, col - 1);
            len = Math.Min(len, Len(row - 1, col));
            len = Math.Min(len, Len(row, col - 1));
            lengths[row, col] = len += 1;
            result = Math.Max(result, len * len);
        }

        return result;

        int Len(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            lengths[row, col] : 0;
    }
}