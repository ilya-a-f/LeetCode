public class Solution
{
    public int[] FindDegrees(int[][] matrix) =>
        [..from row in matrix select row.Sum()];
}