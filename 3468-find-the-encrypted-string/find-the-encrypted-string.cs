public class Solution
{
    public string GetEncryptedString(ReadOnlySpan<char> s, int k)
    {
        var buf = new char[s.Length];
        var i = k % s.Length;
        var j = s.Length - i;
        s[..i].CopyTo(buf.AsSpan(j..));
        s[i..].CopyTo(buf.AsSpan(..j));
        return new string(buf);
    }
}