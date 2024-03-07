public class Solution
{
    public int[][] Transpose(int[][] matrix) =>
        matrix[0].Select((_, c) => matrix.Select(r => r[c]).ToArray()).ToArray();
}