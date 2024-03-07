public class Solution
{
    public int[][] Transpose(int[][] matrix) =>
        Enumerable.Range(0, matrix.First().Length)
            .Select(col => GetColumn(matrix, col).ToArray())
            .ToArray();


    public IEnumerable<int> GetColumn(int[][] matrix, int col)
    {
        foreach (var row in matrix)
            yield return row[col];
    }
}