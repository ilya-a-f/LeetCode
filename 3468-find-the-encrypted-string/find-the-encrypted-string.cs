public class Solution
{
    public string GetEncryptedString(string s, int k) =>
        string.Concat(Enumerable.Range(k, s.Length).Select(i => s[i % s.Length]));
}