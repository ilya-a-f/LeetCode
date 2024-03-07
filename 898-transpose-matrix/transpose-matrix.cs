public class Solution
{
    public int[][] Transpose(int[][] matrix)
    {
        return Enumerable.Range(0, matrix[0].Length)
            .Select(col => GetColumn(col).ToArray())
            .ToArray();

        IEnumerable<int> GetColumn(int col)
        {
            foreach (var row in matrix)
                yield return row[col];
        }
    }
}