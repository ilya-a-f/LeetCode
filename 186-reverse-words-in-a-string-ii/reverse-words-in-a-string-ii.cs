public class Solution
{
    public void ReverseWords(char[] s)
    {
        for (int start = 0, end = 0; end <= s.Length; end++)
        {
            if (end == s.Length || s[end] == ' ')
            {
                s.AsSpan(start..end).Reverse();
                start = end + 1;
            }
        }

        Array.Reverse(s);
    }
}