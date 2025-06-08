public class Solution
{
    public string MakeFancyString(string s)
    {
        var prev = '\0';
        var prevprev = '\0';
        var buf = new StringBuilder();

        foreach (var curr in s)
        {
            if (curr != prev || curr != prevprev)
            {
                buf.Append(curr);
                prevprev = prev;
                prev = curr;
            }
        }

        return buf.ToString();
    }
}