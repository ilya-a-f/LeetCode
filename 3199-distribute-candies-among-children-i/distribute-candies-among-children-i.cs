public class Solution
{
    public int DistributeCandies(int n, int limit) =>
    (
        from n1 in Enumerable.Range(0, limit + 1)
        from n2 in Enumerable.Range(0, limit + 1)
        select 0 <= (n - n1 - n2) && (n - n1 - n2) <= limit
    ).Count(t => t);
}