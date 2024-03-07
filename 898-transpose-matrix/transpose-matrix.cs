public class Solution
{
    public int[][] Transpose(int[][] matrix)
    {
        var result =
            from col in Enumerable.Range(0, matrix[0].Length)
            select GetColumn(matrix, col).ToArray();

        return result.ToArray();
    }

    public IEnumerable<int> GetColumn(int[][] matrix, int col)
    {
        foreach (var row in matrix)
            yield return row[col];
    }
}