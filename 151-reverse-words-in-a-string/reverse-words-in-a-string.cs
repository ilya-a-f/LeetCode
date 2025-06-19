public class Solution
{
    public string ReverseWords(string s)
    {
        var n = s.Length;
        var result = new StringBuilder();

        for (int beg = n - 1, end = n; beg >= -1; beg--)
        {
            if (beg == -1 || s[beg] == ' ')
            {
                if (end - beg - 1 > 0)
                {
                    result.Append(s, beg + 1, end - beg - 1);
                    result.Append(' ');
                }

                end = beg;
            }
        }

        result.Length -= 1;
        return result.ToString();
    }
}