public class Solution
{
    public string GetEncryptedString(string s, int k)
    {
        var buf = new char[s.Length];
        var tgt = buf.AsSpan();
        var src = s.AsSpan();

        var i = k % s.Length;
        var j = s.Length - i;

        src[..i].CopyTo(tgt[j..]);
        src[i..].CopyTo(tgt[..j]);

        return new string(buf);
    }
}