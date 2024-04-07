public class Solution
{
    public int[] GetNoZeroIntegers(int n) => Enumerable.Range(1, n)
        .Where(a => !$"{a}{n - a}".Contains('0'))
        .Select(a => new[] { a, n - a })
        .FirstOrDefault();
}