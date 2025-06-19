public class Solution
{
    public string ReverseWords(string s)
    {
        var buf = s.Reverse().ToArray();
        var result = new StringBuilder(s.Length);

        for (int i = 0, start = 0; i <= buf.Length; i++)
        {
            if ((i == buf.Length || buf[i] == ' '))
            {
                if (i - start > 0)
                {
                    for (var j = i - 1; j >= start; j--)
                        result.Append(buf[j]);

                    result.Append(' ');
                }

                start = i + 1;
            }
        }
        
        result.Length -= 1;
        return result.ToString();
    }
}