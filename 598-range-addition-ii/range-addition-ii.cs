public class Solution
{
    public int MaxCount(int m, int n, int[][] ops) =>
        ops.Select(o => o[0]).DefaultIfEmpty(m).Min() *
        ops.Select(o => o[1]).DefaultIfEmpty(n).Min();
}