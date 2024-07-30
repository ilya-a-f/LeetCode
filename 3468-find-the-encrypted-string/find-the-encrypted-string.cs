public class Solution
{
    public string GetEncryptedString(ReadOnlySpan<char> s, int k)
    {
        Span<char> buf = stackalloc char[s.Length];
        var i = k % s.Length;
        var j = s.Length - i;
        s[..i].CopyTo(buf[j..]);
        s[i..].CopyTo(buf[..j]);
        return new string(buf);
    }
}