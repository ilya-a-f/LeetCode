public class Solution
{
    public int[] GetNoZeroIntegers(int n) => Enumerable.Range(1, n)
        .Where(i => !$"{i}{n - i}".Contains('0'))
        .Select(i => new[] { i, n - i })
        .FirstOrDefault();
}