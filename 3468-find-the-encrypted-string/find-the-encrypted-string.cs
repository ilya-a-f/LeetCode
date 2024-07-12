public class Solution
{
    public string GetEncryptedString(string s, int k) =>
        string.Concat(s.Concat(s).Skip(k % s.Length).Take(s.Length));
}