public class Solution
{
    public string ReverseWords(string s)
    {
        var n = s.Length;
        var result = new StringBuilder(n);

        for (int beg = n, end = n; beg >= 0; beg--)
        {
            if (beg == 0 || s[beg - 1] == ' ')
            {               
                if (end != beg)
                {
                    result.Append(s, beg, end - beg);
                    result.Append(' ');
                }

                end = beg - 1;
            }
        }

        result.Length -= 1;
        return result.ToString();
    }
}