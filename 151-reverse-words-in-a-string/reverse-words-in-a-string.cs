public class Solution
{
    public string ReverseWords(string s)
    {
        var result = new StringBuilder(s.Length);
        var n = s.Length;

        for (int i = n - 1, end = n; i >= -1; i--)
        {
            if (i == -1 || s[i] == ' ')
            {
                if (end - i > 1)
                {
                    for (var j = i + 1; j < end; j++)
                        result.Append(s[j]);

                    result.Append(' ');
                }

                end = i;
            }
        }

        result.Length -= 1;
        return result.ToString();
    }
}