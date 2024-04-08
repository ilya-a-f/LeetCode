public class Solution
{
    public int DistributeCandies(int n, int limit) =>
    (
        from n1 in Enumerable.Range(0, limit + 1)
        from n2 in Enumerable.Range(0, limit + 1)
        let n3 = n - n1 - n2
        where 0 <= n3 && n3 <= limit
        select 1
    ).Count();
}