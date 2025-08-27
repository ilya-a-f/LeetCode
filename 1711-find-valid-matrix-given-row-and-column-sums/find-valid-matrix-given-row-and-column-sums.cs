public class Solution
{
    public int[][] RestoreMatrix(int[] rowSum, int[] colSum)
    {
        var rows = rowSum.Length;
        var cols = colSum.Length;
        var result = new int[rows][];

        for (var row = 0; row < rows; row++)
        for (var col = 0; col < cols; col++)
        {
            result[row] ??= new int[cols];
            result[row][col] = Math.Min(rowSum[row], colSum[col]);
            rowSum[row] -= result[row][col];
            colSum[col] -= result[row][col];
        }

        return result;
    }
}