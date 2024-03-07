public class Solution
{
    public int[][] Transpose(int[][] matrix) =>
        matrix[0].Select((_, n) => matrix.Select(r => r[n]).ToArray()).ToArray();
}