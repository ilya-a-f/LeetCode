public class Solution
{
    public int CountTriples(int n) =>
    (
        from a in Enumerable.Range(1, n)
        from b in Enumerable.Range(1, n)
        let a2b2 = a * a + b * b
        let c = (int)Math.Sqrt(a2b2)
        where c * c == a2b2 && c <= n
        select c
    ).Count();
}