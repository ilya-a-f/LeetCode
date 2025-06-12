public class Solution
{
    public void ReverseWords(char[] s)
    {
        Array.Reverse(s);
        var span = s.AsSpan();

        for (int start = 0, end = 0; end <= s.Length; end++)
        {
            if (end == s.Length || s[end] == ' ')
            {
                span[start..end].Reverse();
                start = end + 1;
            }
        }
    }
}