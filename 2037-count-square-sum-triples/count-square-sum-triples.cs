public class Solution
{
    public int CountTriples(int n) =>
    (
        from a in Enumerable.Range(1, n)
        from b in Enumerable.Range(a, n - a)
        let a2b2 = a * a + b * b
        let c = Math.Sqrt(a2b2)
        where c == (int)c && c <= n
        select 2
    ).Sum();
}