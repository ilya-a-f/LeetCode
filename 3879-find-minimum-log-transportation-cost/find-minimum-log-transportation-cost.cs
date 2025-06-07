public class Solution
{
    public long MinCuttingCost(int n, int m, int k) =>
        n <= k && m <= k ? 0 : k * (long.Max(n, m) - k);
}