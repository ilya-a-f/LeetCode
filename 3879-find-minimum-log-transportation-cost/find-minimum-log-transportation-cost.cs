public class Solution
{
    public long MinCuttingCost(int n, int m, int k) =>
        Math.Max(n, m) <= k ? 0 : 1L * k * (Math.Max(n, m) - k);
}