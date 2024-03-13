public class Solution
{
    public int MaxCount(int m, int n, int[][] ops) =>
        ops.Any() ? ops.Min(x => x[0]) * ops.Min(x => x[1]) : m * n;
}