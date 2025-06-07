public class Solution
{
    public long MinCuttingCost(int n, int m, int k) =>
        new long[] { n - k, m - k, 0 }.Max() * k;
}