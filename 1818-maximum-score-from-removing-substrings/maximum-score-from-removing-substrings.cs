public class Solution
{
    public int MaximumGain(string s, int x, int y)
    {
        var buf = new StringBuilder(s);

        return (x > y) ?
            Remove(buf, "ab") * x + Remove(buf, "ba") * y :
            Remove(buf, "ba") * y + Remove(buf, "ab") * x ;
    }

    private int Remove(StringBuilder buf, string sub)
    {
        var copied = 0;

        for (var i = 0; i < buf.Length; i++)
        {
            buf[copied++] = buf[i];

            if (copied >= 2 && buf[copied - 2] == sub[0] &&
                copied >= 1 && buf[copied - 1] == sub[1])
                copied -= 2;
        }

        var removed = (buf.Length - copied) / 2;
        buf.Length = copied;
        return removed;
    }
}