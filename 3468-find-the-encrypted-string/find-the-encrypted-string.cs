public class Solution
{
    public string GetEncryptedString(string s, int k) =>
        new StringBuilder(s.Length)
            .AppendJoin(string.Empty, Enumerable.Range(k, s.Length)
                .Select(i => s[i % s.Length]))
                .ToString();
}