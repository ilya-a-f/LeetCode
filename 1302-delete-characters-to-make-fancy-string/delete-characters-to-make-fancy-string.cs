public class Solution
{
    public string MakeFancyString(string s)
    {
        var prev = '\0';
        var prevprev = '\0';
        var buf = new StringBuilder();

        foreach (var curr in s)
        {
            if (curr != prevprev || curr != prev)
                buf.Append(curr);

            (prev, prevprev) = (curr, prev);
        }

        return buf.ToString();
    }
}