public class Solution
{
    public int[] FindDegrees(int[][] matrix) =>
        matrix.Select(row => row.Sum()).ToArray();
}