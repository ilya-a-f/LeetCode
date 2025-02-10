public class Solution
{
    public string ClearDigits(string s)
    {
        var buf = new StringBuilder(s.Length);

        foreach (var c in s)
        {
            if (char.IsDigit(c))
                buf.Length -= 1;
            else
                buf.Append(c);
        }

        return buf.ToString();
    }
}