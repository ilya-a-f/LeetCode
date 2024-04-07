public class Solution
{
    public int[] GetNoZeroIntegers(int n) =>
    (
        from a in Enumerable.Range(1, n)
        where !a.ToString().Contains('0')
        let b = n - a
        where !b.ToString().Contains('0')
        select new[] { a, b }
    ).FirstOrDefault();
}