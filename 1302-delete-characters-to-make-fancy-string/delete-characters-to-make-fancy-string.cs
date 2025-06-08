public class Solution
{
    public string MakeFancyString(string s)
    {
        var buf = new StringBuilder();
        var prev = null as char?;
        var counter = 0;

        foreach (var c in s)
        {
            counter = prev == c ? counter + 1 : 1;

            if (counter <= 2)
                buf.Append(c);

            prev = c;
        }

        return buf.ToString();
    }
}