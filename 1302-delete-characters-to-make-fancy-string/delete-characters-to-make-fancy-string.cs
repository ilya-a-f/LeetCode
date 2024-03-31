public class Solution
{
    public string MakeFancyString(string s) =>
        new StringBuilder().AppendJoin(string.Empty,
            Enumerable.Range(0, s.Length)
                .Where(i => i < 2 || s[i] != s[i-1] || s[i] != s[i-2])
                .Select(i => s[i]))
        .ToString();
}