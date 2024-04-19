public class Solution
{
    public bool IsToeplitzMatrix(int[][] matrix) =>
    (
        from i in Enumerable.Range(1, matrix.Length - 1)
        from j in Enumerable.Range(1, matrix.First().Length - 1)
        select matrix[i - 1][j - 1] == matrix[i][j]
    ).All(t => t);
}