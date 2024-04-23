public class Solution
{
    public int[] RowAndMaximumOnes(int[][] mat) => mat
        .Select((row, i) => new[] { i, row.Sum() })
        .MaxBy(a => a[1]);
}