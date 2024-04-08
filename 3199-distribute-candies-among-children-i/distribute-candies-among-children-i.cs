public class Solution
{
    public int DistributeCandies(int n, int limit) =>
        Enumerable.Range(0, limit + 1).Sum(n1 =>
        Enumerable.Range(0, limit + 1).Sum(n2 =>
        Enumerable.Range(0, limit + 1).Sum(n3 =>
            n1 + n2 + n3 == n ? 1 : 0)));
}