public class Solution
{
    public int[] GetNoZeroIntegers(int n) => Enumerable.Range(1, n)
        .SkipWhile(i => $"{i}{n - i}".Contains('0'))
        .Select(i => new[] { i, n - i })
        .First();
}