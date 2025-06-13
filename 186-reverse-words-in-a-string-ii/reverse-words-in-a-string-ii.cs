public class Solution
{
    public void ReverseWords(char[] s)
    {
        for (int start = 0, end = 0; end <= s.Length; end++)
        {
            if (end == s.Length || char.IsWhiteSpace(s[end]))
            {
                Array.Reverse(s, start, end - start);
                start = end + 1;
            }
        }

        Array.Reverse(s);
    }
}