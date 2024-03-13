public class Solution
{
    public int MaxCount(int m, int n, int[][] ops) =>
        ops.Select(op => op[0]).DefaultIfEmpty(m).Min() *
        ops.Select(op => op[1]).DefaultIfEmpty(n).Min();
}