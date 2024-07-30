public class Solution
{
    public string GetEncryptedString(string s, int k) =>
        Enumerable.Range(k, s.Length)
            .Select(i => s[i % s.Length])
            .Aggregate(string.Empty, (a, c) => a + c);
}