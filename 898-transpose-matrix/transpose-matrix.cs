public class Solution
{
    public int[][] Transpose(int[][] matrix) =>
        matrix.First().Select((_, n) => matrix.Select(r => r[n]).ToArray()).ToArray();
}