public class Solution
{
    public int[][] Transpose(int[][] matrix) =>
    (from c in Enumerable.Range(0, matrix[0].Length)
    select (from r in matrix select r[c]).ToArray()).ToArray();
}