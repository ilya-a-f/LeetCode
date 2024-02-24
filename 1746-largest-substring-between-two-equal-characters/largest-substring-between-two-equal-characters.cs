public class Solution
{
    public int MaxLengthBetweenEqualCharacters(string s) =>
        Enumerable.Range(0, s.Length)
            .GroupBy(i => s[i])
            .Max(g => g.Last() - g.First() - 1);
}