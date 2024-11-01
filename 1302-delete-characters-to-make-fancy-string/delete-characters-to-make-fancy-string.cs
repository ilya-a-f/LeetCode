public class Solution
{
    public string MakeFancyString(string s)
    {
        var buf = new StringBuilder();

        foreach (var c in s)
        {
            if (buf is not [.., var a, var b] || c != a || c != b)
                buf.Append(c);
        }

        return buf.ToString();
        
    }
}