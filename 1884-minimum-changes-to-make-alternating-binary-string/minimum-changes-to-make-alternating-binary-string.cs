public class Solution
{
    public int MinOperations(string s)
    {
        var count = Enumerable
            .Range(0, s.Length)
            .Count(i => s[i] - '0' == i % 2);

        return Math.Min(count, s.Length - count);
    }
}