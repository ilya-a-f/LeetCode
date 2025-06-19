public class Solution
{
    public string ReverseWords(string s)
    {
        var n = s.Length;
        var result = new StringBuilder();

        for (int beg = n, end = n; beg >= 0; beg--)
        {
            if (beg == 0 || s[beg - 1] == ' ')
            {
                if (result.Length > 0 && end > beg)
                    result.Append(' ');

                if (end > beg)
                    result.Append(s, beg, end - beg);

                end = beg - 1;
            }
        }

        return result.ToString();
    }
}