public class Solution
{
    public int MaxCount(int m, int n, int[][] ops) =>
        ops.DefaultIfEmpty([m, n]).Min(x => x[0]) * ops.DefaultIfEmpty([m, n]).Min(x => x[1]);
}