public class Solution
{
    public int[] GetNoZeroIntegers(int n) =>
    (
        from a in Enumerable.Range(1, n)
        let b = n - a
        where !$"{a}{b}".Contains('0')
        select new[] { a, b }
    ).FirstOrDefault();
}