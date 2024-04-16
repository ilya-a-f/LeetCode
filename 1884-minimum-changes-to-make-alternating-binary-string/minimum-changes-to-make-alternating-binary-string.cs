public class Solution
{
    public int MinOperations(string s) => Math.Min
    (
        Enumerable.Range(0, s.Length).Count(i => s[i] - '0' == i % 2),
        Enumerable.Range(0, s.Length).Count(i => s[i] - '0' != i % 2)
    );
}