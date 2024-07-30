public class Solution
{
    public string GetEncryptedString(string s, int k)
    {
        Span<char> buf = stackalloc char[s.Length];
        var i = k % s.Length;
        var j = s.Length - i;
        s.AsSpan(..i).CopyTo(buf[j..]);
        s.AsSpan(i..).CopyTo(buf[..j]);
        return new string(buf);
    }
}