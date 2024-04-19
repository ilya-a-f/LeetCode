public class Solution
{
    public bool IsToeplitzMatrix(int[][] matrix) =>
    (
        from i in Enumerable.Range(0, matrix.Length - 1)
        from j in Enumerable.Range(0, matrix[0].Length - 1)
        select matrix[i][j] == matrix[i + 1][j + 1]
    ).All(t => t);
}