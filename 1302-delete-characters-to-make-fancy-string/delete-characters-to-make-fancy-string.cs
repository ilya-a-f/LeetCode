public class Solution
{
    public string MakeFancyString(string s)
    {
        var buf = new StringBuilder(s.Length);
        var prev = null as char?;
        var counter = 0;

        foreach (var c in s)
        {
            if (c == prev)
            {
                if (++counter <= 2)
                    buf.Append(c);
            }
            else
            {
                prev = c;
                counter = 1;
                buf.Append(c);
            }
        }

        return buf.ToString();
    }
}