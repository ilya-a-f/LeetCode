public class Solution
{
    public string GetEncryptedString(ReadOnlySpan<char> s, int k)
    {
        var arr = new char[s.Length];
        var buf = arr.AsSpan();
        var i = k % s.Length;
        var j = s.Length - i;
        s[..i].CopyTo(buf[j..]);
        s[i..].CopyTo(buf[..j]);
        return new string(arr);
    }
}