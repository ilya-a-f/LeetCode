public class Solution
{
    public string MakeFancyString(string s)
    {
        var buf = new StringBuilder();
        var prevprev = '\0';
        var prev = '\0';

        foreach (var curr in s)
        {
            if (prevprev != curr || prev != curr)
                buf.Append(curr);

            prevprev = prev;
            prev = curr;
        }

        return buf.ToString();
    }
}