public class Solution
{
    public int DistributeCandies(int n, int limit) =>
        Enumerable.Range(0, limit + 1)
            .Sum(n1 => Enumerable.Range(0, limit + 1).Sum(n2 =>
            {
                var n3 = n - n1 - n2;
                return 0 <= n3 && n3 <= limit ? 1 : 0;
            }));
}