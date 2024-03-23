public class Solution
{
    public bool IsSubstringPresent(string s) =>
        Enumerable.Range(0, s.Length - 1)
            .Any(i => s.Contains("" + s[i + 1] + s[i]));
}