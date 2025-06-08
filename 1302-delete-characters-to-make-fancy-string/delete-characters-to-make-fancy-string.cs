public class Solution
{
    public string MakeFancyString(string s)
    {
        var buf = new StringBuilder();

        foreach (var c in s)
        {
            if (buf.Length < 2 || buf[^2] != c || buf[^1] != c)
                buf.Append(c);
        }

        return buf.ToString();
    }
}